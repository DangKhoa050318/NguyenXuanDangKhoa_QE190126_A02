using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;
using BusinessLogicLayer.Services.Implementations;
using BusinessLogicLayer.Services.Interfaces;
using NguyenXuanDangKhoaWPF.ViewModels.Base;
using NguyenXuanDangKhoaWPF.Views.Admin;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace NguyenXuanDangKhoaWPF.ViewModels.Admin
{
    public class BookingManagementViewModel : ViewModelBase
    {
        private readonly IBookingService _bookingService;
        private ObservableCollection<BookingReservation> _allBookings;

        private ObservableCollection<BookingReservation> _bookings;
        public ObservableCollection<BookingReservation> Bookings
        {
            get => _bookings;
            set => SetProperty(ref _bookings, value);
        }

        private BookingReservation _selectedBooking;
        public BookingReservation SelectedBooking
        {
            get => _selectedBooking;
            set => SetProperty(ref _selectedBooking, value);
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        public ICommand LoadBookingsCommand { get; }
        public ICommand AddBookingCommand { get; }
        public ICommand UpdateBookingCommand { get; }
        public ICommand DeleteBookingCommand { get; }
        public ICommand SearchCommand { get; }

        public BookingManagementViewModel()
        {
            _bookingService = new BookingService();

            LoadBookingsCommand = new RelayCommand(LoadBookings);
            SearchCommand = new RelayCommand(SearchBookings);
            AddBookingCommand = new RelayCommand(AddBooking);
            UpdateBookingCommand = new RelayCommand(UpdateBooking, CanModify);
            DeleteBookingCommand = new RelayCommand(DeleteBooking, CanModify);

            LoadBookings();
        }

        private void LoadBookings()
        {
            SearchText = string.Empty;
            _allBookings = new ObservableCollection<BookingReservation>(_bookingService.GetAllBookings());
            Bookings = _allBookings;
        }

        private void SearchBookings()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Bookings = _allBookings;
                return;
            }
            string lowerSearchText = SearchText.ToLower();
            Bookings = new ObservableCollection<BookingReservation>(
                _allBookings.Where(b => b.Customer.CustomerFullName.ToLower().Contains(lowerSearchText))
            );
        }

        private bool CanModify()
        {
            return SelectedBooking != null;
        }

        private void DeleteBooking()
        {
            var result = MessageBox.Show($"Are you sure you want to delete Booking ID {SelectedBooking.BookingReservationID}?",
                                         "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _bookingService.DeleteBooking(SelectedBooking.BookingReservationID);
                LoadBookings();
            }
        }

        private void AddBooking()
        {
            
            BookingDialog dialog = new BookingDialog(null);
            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                _bookingService.AddBooking(dialog.Booking);
                LoadBookings();
            }
        }

        private void UpdateBooking()
        {
            var bookingToUpdate = new BookingReservation
            {
                BookingReservationID = SelectedBooking.BookingReservationID,
                BookingDate = SelectedBooking.BookingDate,
                TotalPrice = SelectedBooking.TotalPrice,
                CustomerID = SelectedBooking.CustomerID,
                BookingStatus = SelectedBooking.BookingStatus
            };

            BookingDialog dialog = new BookingDialog(bookingToUpdate);
            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                _bookingService.UpdateBooking(dialog.Booking);
                LoadBookings();
            }
        }
    }
}
