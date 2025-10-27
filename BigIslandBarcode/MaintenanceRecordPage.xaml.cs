using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace BigIslandBarcode
{
	public partial class MaintenanceRecordPage : ContentPage
	{
		private MaintenanceRecord _record;

		public MaintenanceRecordPage(MaintenanceRecord record)
		{
			InitializeComponent();
			_record = record;
			BindFields();
		}

		private void BindFields()
		{
			MachineIdLabel.Text = _record.MachineId;
			PerformedByEntry.Text = _record.PerformedBy;
			DescriptionEntry.Text = _record.WorkDescription;
			BearingWearEntry.Text = _record.BearingWearPercent.ToString(CultureInfo.InvariantCulture);
			BeltStretchEntry.Text = _record.BeltStretchMm.ToString(CultureInfo.InvariantCulture);
			TemperatureEntry.Text = _record.TemperatureC.ToString(CultureInfo.InvariantCulture);
		}

		async void OnSaveClicked(object sender, EventArgs e)
		{
			_record.PerformedBy = PerformedByEntry.Text?.Trim() ?? string.Empty;
			_record.WorkDescription = DescriptionEntry.Text?.Trim() ?? string.Empty;
			if (double.TryParse(BearingWearEntry.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var wear))
				_record.BearingWearPercent = wear;
			if (double.TryParse(BeltStretchEntry.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var stretch))
				_record.BeltStretchMm = stretch;
			if (double.TryParse(TemperatureEntry.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var temp))
				_record.TemperatureC = temp;

			await AppDatabase.Instance.UpdateRecordAsync(_record);
			await DisplayAlert("Сохранено", "Запись обновлена", "OK");
			await Navigation.PopAsync();
		}

		async void OnDeleteClicked(object sender, EventArgs e)
		{
			var confirm = await DisplayAlert("Удалить", "Удалить запись?", "Да", "Нет");
			if (!confirm) return;

			await AppDatabase.Instance.DeleteRecordAsync(_record);
			await Navigation.PopAsync();
		}
	}
}


