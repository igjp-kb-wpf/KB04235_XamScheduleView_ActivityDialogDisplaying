using Infragistics.Controls.Schedules;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KB4235_SampleApp1
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Resource> resources = new ObservableCollection<Resource>();
        private ObservableCollection<ResourceCalendar> calendars = new ObservableCollection<ResourceCalendar>();
        private ObservableCollection<Appointment> appointments = new ObservableCollection<Appointment>();
        private ObservableCollection<Infragistics.Controls.Schedules.Task> tasks = new ObservableCollection<Infragistics.Controls.Schedules.Task>();
        private int maxAppointmentID = -1;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            resources.Add(new Resource
            {
                Id = "own1",
                Name = "Owner 1"
            });
            resources.Add(new Resource
            {
                Id = "own2",
                Name = "Owner 2"
            });


            calendars.Add(new ResourceCalendar
            {
                Id = "cal1",
                OwningResourceId = "own1"
            });
            calendars.Add(new ResourceCalendar
            {
                Id = "cal2",
                OwningResourceId = "own2"
            });

            DateTime dtNow = DateTime.Now;

            DateTime start = DateTime.Today.AddHours(dtNow.Hour).ToUniversalTime();
            DateTime end = start.AddHours(3).ToUniversalTime();
            maxAppointmentID++;
            appointments.Add(CreateAppointment(maxAppointmentID.ToString(), "cal1", "own1", "subject1", "description1", start, end));

            start = end.ToUniversalTime();
            end = start.AddHours(3).ToUniversalTime();
            maxAppointmentID++;
            appointments.Add(CreateAppointment(maxAppointmentID.ToString(), "cal1", "own1", "subject2", "description2", start, end));

            start = end.ToUniversalTime();
            end = start.AddHours(3).ToUniversalTime();
            maxAppointmentID++;
            appointments.Add(CreateAppointment(maxAppointmentID.ToString(), "cal2", "own2", "subject3", "description3", start, end));

            start = end.ToUniversalTime();
            end = start.AddHours(3).ToUniversalTime();
            maxAppointmentID++;
            appointments.Add(CreateAppointment(maxAppointmentID.ToString(), "cal2", "own2", "subject4", "description4", start, end));

            start = end.ToUniversalTime();
            end = start.AddHours(3).ToUniversalTime();
            maxAppointmentID++;
            appointments.Add(CreateAppointment(maxAppointmentID.ToString(), "cal2", "own2", "subject5", "description5", start, end));

            dataConnector.ResourceItemsSource = resources;
            dataConnector.ResourceCalendarItemsSource = calendars;
            dataConnector.AppointmentItemsSource = appointments;
            dataConnector.TaskItemsSource = tasks;

            scheduleView.TimeslotInterval = new TimeSpan(1, 0, 0);
        }

        private Appointment CreateAppointment(string id, string calId, string resId, string subj, string desc, DateTime start, DateTime end)
        {
            Appointment appt = new Appointment
            {
                Id = id,
                OwningCalendarId = calId,
                OwningResourceId = resId,
                Subject = subj,
                Description = desc,
                Start = start,
                End = end
            };

            return appt;
        }

        private void dataManager_ActivityDialogDisplaying(object sender, ActivityDialogDisplayingEventArgs e)
        {
            // オーナーや予定、時間枠の情報を取得する。
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Resource: ID=" + e.Activity.OwningResourceId + ", Name=" + e.Activity.OwningResource.Name);
            sb.AppendLine("Timeslot: Start=" + e.Activity.Start.ToLocalTime().ToString("yyyy/MM/dd HH:mm") + ", End=" + e.Activity.End.ToLocalTime().ToString("yyyy/MM/dd HH:mm"));
            sb.AppendLine("Task: ID=" + e.Activity.Id + ", Subject=" + e.Activity.Subject);

            MessageBox.Show(sb.ToString());

            // (任意)イベントをキャンセルしてダイアログが開くのを抑止する。
            e.Cancel = true;
        }
    }
}
