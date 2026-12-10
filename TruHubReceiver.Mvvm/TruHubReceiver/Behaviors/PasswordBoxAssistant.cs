using System.Windows;
using System.Windows.Controls;

namespace TruHubReceiver.Behaviors
{
	/// <summary>
	/// PasswordBox.Password bindable nahi hota; ye attached property usse ViewModel se bind karti hai.
	/// </summary>
	public static class PasswordBoxAssistant
	{
		public static readonly DependencyProperty BoundPasswordProperty =
			DependencyProperty.RegisterAttached(
				"BoundPassword",
				typeof(string),
				typeof(PasswordBoxAssistant),
				new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnBoundPasswordChanged));

		private static readonly DependencyProperty IsUpdatingProperty =
			DependencyProperty.RegisterAttached("IsUpdating", typeof(bool), typeof(PasswordBoxAssistant));

		private static readonly DependencyProperty IsHookedProperty =
			DependencyProperty.RegisterAttached("IsHooked", typeof(bool), typeof(PasswordBoxAssistant));

		public static string? GetBoundPassword(DependencyObject d) => (string?)d.GetValue(BoundPasswordProperty);

		public static void SetBoundPassword(DependencyObject d, string? value) => d.SetValue(BoundPasswordProperty, value);

		private static void OnBoundPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (d is not PasswordBox box)
				return;

			if (!(bool)box.GetValue(IsHookedProperty))
			{
				box.PasswordChanged += OnPasswordChanged;
				box.SetValue(IsHookedProperty, true);
			}

			if (!(bool)box.GetValue(IsUpdatingProperty))
				box.Password = (string?)e.NewValue ?? string.Empty;
		}

		private static void OnPasswordChanged(object sender, RoutedEventArgs e)
		{
			var box = (PasswordBox)sender;
			box.SetValue(IsUpdatingProperty, true);
			SetBoundPassword(box, box.Password);
			box.SetValue(IsUpdatingProperty, false);
		}
	}
}
