using System.Data;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

string baseDir = AppContext.BaseDirectory;

string dbPath = Path.GetFullPath(Path.Combine(baseDir, @"..\monstersData\MonsterEnergy.db"));

Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

string finalConnectionString = $"Data Source={dbPath}";

builder.Services.AddScoped<IDbConnection>(_ => new SqliteConnection(finalConnectionString));

var app = builder.Build();

using (var dbConnection = new SqliteConnection(finalConnectionString))
{
    dbConnection.Open();

    using var command = dbConnection.CreateCommand();
    command.CommandText = """
        CREATE TABLE IF NOT EXISTS Monsters
        (
            MonsterId INTEGER PRIMARY KEY AUTOINCREMENT,
            Image TEXT NOT NULL,
            Name TEXT NOT NULL,
            Number INT NOT NULL,
            Type TEXT NOT NULL,
            Price NUMERIC NOT NULL CHECK (Price >= 0),
            Taste TEXT NOT NULL,
            Mark INT NOT NULL CHECK (Mark > 0 AND Mark < 11),
            Date DATE NOT NULL,
            Design TEXT NULL
        );
        """;
    command.ExecuteNonQuery();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
