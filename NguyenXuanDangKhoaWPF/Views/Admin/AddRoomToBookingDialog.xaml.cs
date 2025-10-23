using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using BusinessObjects;
using BusinessLogicLayer.Services.Implementations;
using BusinessLogicLayer.Services.Interfaces;

namespace NguyenXuanDangKhoaWPF.Views.Admin
{
    /// <summary>
    /// Interaction logic for AddRoomToBookingDialog.xaml
    /// </summary>
    public partial class AddRoomToBookingDialog : Window
    {
        public BookingDetail NewDetail { get; private set; }

        private readonly IRoomService _roomService;
        private List<RoomInformation> _availableRooms;

        public AddRoomToBookingDialog()
        {
            InitializeComponent();
            _roomService = new RoomService();
            LoadRooms();

            StartDatePicker.SelectedDate = DateTime.Today;
            EndDatePicker.SelectedDate = DateTime.Today.AddDays(1);
        }

        private void LoadRooms()
        {
            _availableRooms = _roomService.GetRooms();
            RoomComboBox.ItemsSource = _availableRooms;
        }

        private void RoomComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RoomComboBox.SelectedItem is RoomInformation selectedRoom)
            {
                PriceTextBox.Text = selectedRoom.RoomPricePerDate.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (RoomComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a room.");
                return;
            }
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select start and end dates.");
                return;
            }
            if (EndDatePicker.SelectedDate <= StartDatePicker.SelectedDate)
            {
                MessageBox.Show("End Date must be after Start Date.");
                return;
            }
            if (!decimal.TryParse(PriceTextBox.Text, out decimal price))
            {
                MessageBox.Show("Invalid price format.");
                return;
            }

            NewDetail = new BookingDetail
            {
                RoomID = (int)RoomComboBox.SelectedValue,
                StartDate = (DateTime)StartDatePicker.SelectedDate,
                EndDate = (DateTime)EndDatePicker.SelectedDate,
                ActualPrice = price
            };

            this.DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
