using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media;

namespace WpfRotationAnimation
{
    public partial class MainWindow : Window
    {
        private bool isAnimating = false;

        public MainWindow()
        {
            InitializeComponent();
            SpeedValueText.Text = SpeedSlider.Value.ToString("F1") + " сек";
        }

        private void StartRotation(double durationSeconds)
        {
            var transform = RotatingElement.RenderTransform as RotateTransform;
            transform.BeginAnimation(RotateTransform.AngleProperty, null);

            var animation = new DoubleAnimation
            {
                From = 0,
                To = 360,
                Duration = TimeSpan.FromSeconds(durationSeconds),
                RepeatBehavior = RepeatBehavior.Forever
            };

            transform.BeginAnimation(RotateTransform.AngleProperty, animation);
        }

        private void StartStopButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isAnimating)
            {
                StartRotation(SpeedSlider.Value);
                isAnimating = true;
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            if (isAnimating)
            {
                var transform = RotatingElement.RenderTransform as RotateTransform;
                transform.BeginAnimation(RotateTransform.AngleProperty, null);
                transform.Angle = 0;
                isAnimating = false;
            }
        }

        private void SpeedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            SpeedValueText.Text = e.NewValue.ToString("F1") + " сек";

            if (isAnimating)
            {
                StartRotation(e.NewValue);
            }
        }
    }
}