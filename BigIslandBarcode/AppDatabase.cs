using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using SQLite;
using Microsoft.Maui.Storage;

namespace BigIslandBarcode
{
	public sealed class AppDatabase
	{
		private static readonly Lazy<AppDatabase> _instance = new(() => new AppDatabase());
		public static AppDatabase Instance => _instance.Value;

		private readonly SQLiteAsyncConnection _connection;

		private AppDatabase()
		{
			var dbPath = Path.Combine(FileSystem.AppDataDirectory, "maintenance.db3");
			_connection = new SQLiteAsyncConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
			_connection.CreateTableAsync<Machine>().Wait();
			_connection.CreateTableAsync<MaintenanceRecord>().Wait();
		}

		public Task<int> UpsertMachineAsync(Machine machine) => _connection.InsertOrReplaceAsync(machine);
        public Task<Machine> GetMachineAsync(string machineId) => _connection.Table<Machine>().FirstOrDefaultAsync(m => m.MachineId == machineId);

		public Task<List<MaintenanceRecord>> GetRecordsAsync(string machineId)
			=> _connection.Table<MaintenanceRecord>().Where(r => r.MachineId == machineId).OrderByDescending(r => r.PerformedAtUtc).ToListAsync();

		public Task<int> AddRecordAsync(MaintenanceRecord record) => _connection.InsertAsync(record);
		public Task<int> UpdateRecordAsync(MaintenanceRecord record) => _connection.UpdateAsync(record);
		public Task<int> DeleteRecordAsync(MaintenanceRecord record) => _connection.DeleteAsync(record);
	}
}


