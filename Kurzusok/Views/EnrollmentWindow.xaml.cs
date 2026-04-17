using Kurzusok.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace Kurzusok
{
    public partial class EnrollmentsWindow : Window
    {
        private ObservableCollection<Jelentkezesek> enrollments = new();

        public EnrollmentsWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadEnrollments();
        }

        private void LoadComboBoxes()
        {
            using var db = new AppDbContext();
            var studs = db.Hallgatoks.AsNoTracking().ToList();
            var courses = db.Kurzusoks.AsNoTracking().ToList();
            cbStudent.ItemsSource = studs;
            cbCourse.ItemsSource = courses;
        }

        private void LoadEnrollments()
        {
            using var db = new AppDbContext();
            var list = db.Jelentkezeseks
                         .Include(j => j.Hallgato)
                         .Include(j => j.Kurzus)
                         .AsNoTracking()
                         .ToList();
            enrollments = new ObservableCollection<Jelentkezesek>(list);
            dgEnrollments.ItemsSource = enrollments;
        }

        private void AddEnrollment_Click(object sender, RoutedEventArgs e)
        {
            if (cbStudent.SelectedItem is not Hallgatok student) { MessageBox.Show("Válassz hallgatót."); return; }
            if (cbCourse.SelectedItem is not Kurzus course) { MessageBox.Show("Válassz kurzust."); return; }

            DateOnly? date = dpEnrollDate.SelectedDate.HasValue ? DateOnly.FromDateTime(dpEnrollDate.SelectedDate.Value) : null;

            using var db = new AppDbContext();
            bool exists = db.Jelentkezeseks.Any(j => j.HallgatoId == student.Id && j.KurzusId == course.Id);
            if (exists) { MessageBox.Show("A hallgató már jelentkezett erre a kurzusra."); return; }

            var j = new Jelentkezesek { HallgatoId = student.Id, KurzusId = course.Id, JelentkezesDatuma = date };
            db.Jelentkezeseks.Add(j);
            db.SaveChanges();
            LoadEnrollments();
            dpEnrollDate.SelectedDate = null;
        }

        private void DeleteEnrollment_Click(object sender, RoutedEventArgs e)
        {
            if (dgEnrollments.SelectedItem is not Jelentkezesek sel) { MessageBox.Show("Válassz jelentkezést a törléshez."); return; }
            if (MessageBox.Show("Tényleg törlöd a jelentkezést?", "Megerősítés", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var entity = db.Jelentkezeseks.FirstOrDefault(x => x.Id == sel.Id);
            if (entity != null)
            {
                db.Jelentkezeseks.Remove(entity);
                db.SaveChanges();
            }
            LoadEnrollments();
        }
    }
}