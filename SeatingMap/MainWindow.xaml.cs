using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace SeatingMap
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Random rnd = new Random();
            List<Seat> seats = new List<Seat>();
            int freeSeats = 0;

            for (int i = 1; i <= 50; i++)
            {
                Seat seat = new Seat
                {
                    SeatNum = i,
                    SeatStatus = rnd.Next(0, 2) == 0 ? SeatStatus.Free : SeatStatus.Occupied
                };
                seats.Add(seat);
                if (seat.SeatStatus == SeatStatus.Free) freeSeats++;
            }

            foreach (Seat seat in seats)
            {
                var uc = new UserControl1(seat);
                uc.MyEvent += UserControl1_MyEvent;
                wp.Children.Add(uc);
            }

            txtStatus.Text = $"Free seats: {freeSeats}";
        }

        private void UserControl1_MyEvent(object? sender, EventArgs e)
        {
            int selectedSeats = 0;
            foreach (UserControl1 uc in wp.Children)
            {
                if (uc.SeatData.SeatStatus == SeatStatus.Selected)
                    selectedSeats++;
                    
            }
            txtStatus.Text = $"Selected seats: {selectedSeats}";
        }

        private void TakeASeat(object sender, RoutedEventArgs e)
        {
            int freeSeats = 0;

            foreach (UserControl1 uc in wp.Children)
            {
                if (uc.SeatData.SeatStatus == SeatStatus.Selected)
                {
                    uc.SeatData.SeatStatus = SeatStatus.Occupied;
                    uc.Rectangle.Fill = Brushes.Red;
                }

                if (uc.SeatData.SeatStatus == SeatStatus.Free)
                    freeSeats++;
            }

            txtStatus.Text = $"Free seats: {freeSeats}";
        }
    }

    public enum SeatStatus { Free, Selected, Occupied }

    public class Seat
    {
        public int SeatNum { get; set; }
        public SeatStatus SeatStatus { get; set; }
    }
}
