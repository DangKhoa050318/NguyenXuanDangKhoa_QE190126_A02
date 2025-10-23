using BusinessLogicLayer.Services.Implementations;
using BusinessLogicLayer.Services.Interfaces;
using BusinessObjects;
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
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;

namespace NguyenXuanDangKhoaWPF.Views.Admin
{
    /// <summary>
    /// Interaction logic for BookingDialog.xaml
    /// </summary>
    public partial class BookingDialog : Window, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(storage, value)) return false;
            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        #endregion
        private BookingReservation _booking;
        public BookingReservation Booking
        {
            get => _booking;
            set => SetProperty(ref _booking, value);
        }
        public Visibility IDVisibility { get; private set; }

        private readonly ICustomerService _customerService;

        public BookingDialog(BookingReservation booking)
        {
            InitializeComponent();
            _customerService = new CustomerService();

            if (booking == null)
            {
                Booking = new BookingReservation();
                this.Title = "Add New Booking";
                IDVisibility = Visibility.Collapsed;
                Booking.BookingDate = System.DateTime.Now;
                Booking.BookingStatus = 1;
                Booking.BookingDetails = new ObservableCollection<BookingDetail>();
            }
            else
            {
                Booking = booking;
                this.Title = "Update Booking";
                IDVisibility = Visibility.Visible;
                Booking.BookingDetails = new ObservableCollection<BookingDetail>(booking.BookingDetails);
            }
            this.DataContext = this;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            CustomerComboBox.ItemsSource = _customerService.GetCustomers();
        }

        private void AddRoom_Click(object sender, RoutedEventArgs e)
        {
            AddRoomToBookingDialog dialog = new AddRoomToBookingDialog();
            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                BookingDetail newDetail = dialog.NewDetail;
                Booking.BookingDetails.Add(newDetail);
                CalculateTotalPrice();
            }
        }

        private void RemoveRoom_Click(object sender, RoutedEventArgs e)
        {
            if (DetailsDataGrid.SelectedItem is BookingDetail selectedDetail)
            {
                Booking.BookingDetails.Remove(selectedDetail);
                CalculateTotalPrice();
            }
            else
            {
                MessageBox.Show("Please select a room detail to remove.");
            }
        }

        private void CalculateTotalPrice()
        {
            decimal total = 0;
            foreach (var detail in Booking.BookingDetails)
            {
                int days = (detail.EndDate - detail.StartDate).Days;
                if (days == 0) days = 1;
                total += (detail.ActualPrice ?? 0) * days;
            }
            Booking.TotalPrice = total;

            var txtTotalPrice = (FindName("TotalPriceTextBox") as TextBox);
            if (txtTotalPrice != null)
            {
                txtTotalPrice.Text = total.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Booking.CustomerID == 0)
            {
                MessageBox.Show("Please select a customer.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!decimal.TryParse(Booking.TotalPrice.ToString(), out _) || !byte.TryParse(Booking.BookingStatus.ToString(), out _))
            {
                MessageBox.Show("Total Price must be a decimal and Status must be a number (byte).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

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
