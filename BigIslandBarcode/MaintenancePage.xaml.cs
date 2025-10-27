using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace BigIslandBarcode
{
	public partial class MaintenancePage : ContentPage
	{
		private readonly string _machineId;

		public MaintenancePage(string machineId)
		{
			InitializeComponent();
			_machineId = machineId;
		}

		protected override async void OnAppearing()
		{
			base.OnAppearing();
			await LoadAsync();
		}

		private async Task LoadAsync()
		{
			var db = AppDatabase.Instance;
			var machine = await db.GetMachineAsync(_machineId) ?? new Machine
			{
				MachineId = _machineId,
				Name = _machineId,
				Location = "",
			};
			await db.UpsertMachineAsync(machine);
			MachineHeader.Text = $"{machine.Name} ({machine.MachineId})";

			RecordsList.ItemsSource = await db.GetRecordsAsync(_machineId);
		}

		private async void OnAddRecordClicked(object sender, EventArgs e)
		{
			var record = new MaintenanceRecord
			{
				MachineId = _machineId,
				PerformedAtUtc = DateTime.UtcNow,
				PerformedBy = PerformedByEntry.Text?.Trim() ?? string.Empty,
				WorkDescription = DescriptionEntry.Text?.Trim() ?? string.Empty,
				BearingWearPercent = ParseDouble(BearingWearEntry.Text),
				BeltStretchMm = ParseDouble(BeltStretchEntry.Text),
				TemperatureC = ParseDouble(TemperatureEntry.Text)
			};

			await AppDatabase.Instance.AddRecordAsync(record);
			PerformedByEntry.Text = DescriptionEntry.Text = BearingWearEntry.Text = BeltStretchEntry.Text = TemperatureEntry.Text = string.Empty;
			await LoadAsync();
		}

		private static double ParseDouble(string s)
		{
			if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
				return v;
			if (double.TryParse(s, out v))
				return v;
			return 0;
		}

		private async void OnRecordSelected(object sender, SelectionChangedEventArgs e)
		{
			if (e.CurrentSelection?.Count > 0 && e.CurrentSelection[0] is MaintenanceRecord rec)
			{
				((CollectionView)sender).SelectedItem = null; // clear selection
				await Navigation.PushAsync(new MaintenanceRecordPage(rec));
			}
		}
	}
}


