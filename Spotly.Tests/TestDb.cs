using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Spotly.Models;

namespace Spotly.Tests
{
    public sealed class TestDb : IDisposable
    {
        private readonly SqliteConnection _connection;

        public TestDb()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
            using var db = NewContext();
            db.Database.EnsureCreated();
        }

        public BookingContext NewContext() =>
            new(new DbContextOptionsBuilder<BookingContext>().UseSqlite(_connection).Options);

        public void Dispose() => _connection.Dispose();
    }
}
