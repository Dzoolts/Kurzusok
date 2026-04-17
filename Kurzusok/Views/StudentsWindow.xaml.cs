using Kurzusok.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Kurzusok
{
    public partial class StudentsWindow : Window
    {
        private ObservableCollection<Hallgatok> students = new();

        public StudentsWindow()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            using var db = new AppDbContext();
            students = new ObservableCollection<Hallgatok>(db.Hallgatoks.AsNoTracking().ToList());
            dgStudents.ItemsSource = students;
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            var name = tbStudentName.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("A név megadása kötelező.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var email = tbStudentEmail.Text?.Trim() ?? string.Empty;
            DateOnly? dob = dpStudentDOB.SelectedDate.HasValue ? DateOnly.FromDateTime(dpStudentDOB.SelectedDate.Value) : null;

            var s = new Hallgatok { Nev = name, Email = email, SzuletesiDatum = dob };
            using var db = new AppDbContext();
            db.Hallgatoks.Add(s);
            db.SaveChanges();
            LoadStudents();
            ClearInputs();
        }

        private void UpdateStudent_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem is not Hallgatok sel)
            {
                MessageBox.Show("Válassz egy hallgatót a listából a módosításhoz.");
                return;
            }
            var name = tbStudentName.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("A név nem lehet üres.");
                return;
            }

            using var db = new AppDbContext();
            var entity = db.Hallgatoks.FirstOrDefault(x => x.Id == sel.Id);
            if (entity == null) { MessageBox.Show("A hallgató nem található."); return; }

            entity.Nev = name;
            entity.Email = tbStudentEmail.Text ?? string.Empty;
            entity.SzuletesiDatum = dpStudentDOB.SelectedDate.HasValue ? DateOnly.FromDateTime(dpStudentDOB.SelectedDate.Value) : null;
            db.SaveChanges();
            LoadStudents();
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem is not Hallgatok sel)
            {
                MessageBox.Show("Válassz egy hallgatót a törléshez.");
                return;
            }
            if (MessageBox.Show($"Törölni szeretnéd: {sel.Nev} ?", "Megerősítés", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var entity = db.Hallgatoks.Include(h => h.Jelentkezeseks).FirstOrDefault(x => x.Id == sel.Id);
            if (entity != null)
            {
                if (entity.Jelentkezeseks.Any())
                    db.Jelentkezeseks.RemoveRange(entity.Jelentkezeseks);
                db.Hallgatoks.Remove(entity);
                db.SaveChanges();
            }
            LoadStudents();
            ClearInputs();
        }

        private void Students_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgStudents.SelectedItem is Hallgatok s)
            {
                tbStudentName.Text = s.Nev;
                tbStudentEmail.Text = s.Email;
                dpStudentDOB.SelectedDate = s.SzuletesiDatum.HasValue ? s.SzuletesiDatum.Value.ToDateTime(new TimeOnly(0, 0)) : null;
            }
        }

        private void ClearInputs()
        {
            tbStudentName.Clear();
            tbStudentEmail.Clear();
            dpStudentDOB.SelectedDate = null;
        }
    }
}