using System;
using SQLite;

namespace BigIslandBarcode
{
	public class Machine
	{
		[PrimaryKey]
		public string MachineId { get; set; } = string.Empty; // encoded in QR

		[Indexed]
		public string Name { get; set; } = string.Empty;

		public string Location { get; set; } = string.Empty;

		public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
	}

	public class MaintenanceRecord
	{
		[PrimaryKey, AutoIncrement]
		public int Id { get; set; }

		[Indexed]
		public string MachineId { get; set; } = string.Empty;

		public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;

		public string PerformedBy { get; set; } = string.Empty;

		public string WorkDescription { get; set; } = string.Empty;

		// Wear parameters
		public double BearingWearPercent { get; set; }
		public double BeltStretchMm { get; set; }
		public double TemperatureC { get; set; }
	}
}


