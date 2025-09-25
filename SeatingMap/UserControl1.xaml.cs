using System;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SeatingMap
{
    public partial class UserControl1 : UserControl
    {
        public event EventHandler? MyEvent;
        public Seat SeatData { get; private set; }

        public UserControl1(Seat seat)
        {
            InitializeComponent();
            this.SeatData = seat;
            this.SeatNum.Text = seat.SeatNum.ToString();
            UpdateColor();

            this.MouseDoubleClick += UserControl1_MouseDoubleClick;
        }

        private void UserControl1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SeatData.SeatStatus == SeatStatus.Free)
                SeatData.SeatStatus = SeatStatus.Selected;
            else if (SeatData.SeatStatus == SeatStatus.Selected)
                SeatData.SeatStatus = SeatStatus.Free;

            UpdateColor();
            MyEvent?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateColor()
        {
            Rectangle.Fill = SeatData.SeatStatus switch
            {
                SeatStatus.Free => Brushes.Green,
                SeatStatus.Selected => Brushes.Orange,
                SeatStatus.Occupied => Brushes.Red,
            };
        }
    }

}
