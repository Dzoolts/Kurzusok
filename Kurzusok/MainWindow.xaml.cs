using System.Windows;

namespace Kurzusok
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenStudents_Click(object sender, RoutedEventArgs e)
        {
            var w = new StudentsWindow();
            w.Owner = this;
            w.Show();
        }

        private void OpenCourses_Click(object sender, RoutedEventArgs e)
        {
            var w = new CoursesWindow();
            w.Owner = this;
            w.Show();
        }

        private void OpenEnrollments_Click(object sender, RoutedEventArgs e)
        {
            var w = new EnrollmentsWindow();
            w.Owner = this;
            w.Show();
        }
    }
}