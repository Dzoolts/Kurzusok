using Kurzusok.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Kurzusok
{
    public partial class CoursesWindow : Window
    {
        private ObservableCollection<Kurzus> courses = new();

        public CoursesWindow()
        {
            InitializeComponent();
            LoadCourses();
        }

        private void LoadCourses()
        {
            using var db = new AppDbContext();
            courses = new ObservableCollection<Kurzus>(db.Kurzusoks.AsNoTracking().ToList());
            dgCourses.ItemsSource = courses;
        }

        private void AddCourse_Click(object sender, RoutedEventArgs e)
        {
            var title = tbCourseTitle.Text?.Trim();
            if (string.IsNullOrEmpty(title)) { MessageBox.Show("Kurzus cím kötelező."); return; }

            if (!decimal.TryParse(tbCoursePrice.Text, out var price)) price = 0m;

            var c = new Kurzus { Cim = title, Leiras = tbCourseDescription.Text ?? string.Empty, Ar = (double?)price };
            using var db = new AppDbContext();
            db.Kurzusoks.Add(c);
            db.SaveChanges();
            LoadCourses();
            ClearInputs();
        }

        private void UpdateCourse_Click(object sender, RoutedEventArgs e)
        {
            if (dgCourses.SelectedItem is not Kurzus sel) { MessageBox.Show("Válassz kurzust a módosításhoz."); return; }
            var title = tbCourseTitle.Text?.Trim();
            if (string.IsNullOrEmpty(title)) { MessageBox.Show("Kurzus cím nem lehet üres."); return; }
            if (!decimal.TryParse(tbCoursePrice.Text, out var price)) price = (decimal)sel.Ar;

            using var db = new AppDbContext();
            var entity = db.Kurzusoks.FirstOrDefault(x => x.Id == sel.Id);
            if (entity == null) { MessageBox.Show("Kurzus nem található."); return; }

            entity.Cim = title;
            entity.Leiras = tbCourseDescription.Text ?? string.Empty;
            entity.Ar = (double?)price;
            db.SaveChanges();
            LoadCourses();
        }

        private void DeleteCourse_Click(object sender, RoutedEventArgs e)
        {
            if (dgCourses.SelectedItem is not Kurzus sel) { MessageBox.Show("Válassz kurzust a törléshez."); return; }
            if (MessageBox.Show($"Törölni szeretnéd a kurzust: {sel.Cim} ?", "Megerősítés", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var entity = db.Kurzusoks.Include(k => k.Jelentkezeseks).FirstOrDefault(x => x.Id == sel.Id);
            if (entity != null)
            {
                if (entity.Jelentkezeseks.Any())
                    db.Jelentkezeseks.RemoveRange(entity.Jelentkezeseks);
                db.Kurzusoks.Remove(entity);
                db.SaveChanges();
            }
            LoadCourses();
        }

        private void Courses_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCourses.SelectedItem is Kurzus c)
            {
                tbCourseTitle.Text = c.Cim;
                tbCoursePrice.Text = c.Ar.ToString();
                tbCourseDescription.Text = c.Leiras;
            }
            else
            {
                ClearInputs();
            }
        }

        private void ClearInputs()
        {
            tbCourseTitle.Clear();
            tbCoursePrice.Clear();
            tbCourseDescription.Clear();
        }
    }
}