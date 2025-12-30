using Data.Abstractions;
using Data.Configuration;
using Domain.Models;
using System.Data;
using System.Text;
using Npgsql;
using Microsoft.Extensions.Options;

namespace Data.Pg
{
    public class PgMenuItemRepository : IMenuItemRepository
    {
        private readonly string _connectionString;

        private const string TableName = "menu_items";

        public PgMenuItemRepository(IOptions<MenuDbOptions> options)
        {
            var value = options?.Value ?? throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(value.ConnectionString))
            {
                throw new InvalidOperationException("MenuDbOptions.ConnectionString is not configured.");
            }

            _connectionString = value.ConnectionString;
        }

        public async Task SaveMenuAsync(IEnumerable<MenuItem> items, CancellationToken cancellationToken = default)
        {
            await EnsureTableExistsAsync(cancellationToken);

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var tx = await connection.BeginTransactionAsync(cancellationToken);

            // Очищаем таблицу и вставляем актуальное меню
            await using (var deleteCmd = new NpgsqlCommand($"DELETE FROM {TableName}", connection, tx))
            {
                await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            const string insertSql =
                $"INSERT INTO {TableName} (id, article, name, price, is_weighted, full_path, barcodes) " +
                "VALUES (@id, @article, @name, @price, @is_weighted, @full_path, @barcodes)";

            foreach (var item in items)
            {
                await using var cmd = new NpgsqlCommand(insertSql, connection, tx);
                cmd.Parameters.AddWithValue("id", item.Id);
                cmd.Parameters.AddWithValue("article", item.Article);
                cmd.Parameters.AddWithValue("name", item.Name);
                cmd.Parameters.AddWithValue("price", item.Price);
                cmd.Parameters.AddWithValue("is_weighted", item.IsWeighted);
                cmd.Parameters.AddWithValue("full_path", item.FullPath);
                // Для простоты баркоды храним как одну строку, разделённую ';'
                cmd.Parameters.AddWithValue("barcodes", string.Join(';', item.Barcodes));

                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await tx.CommitAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<MenuItem>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            await EnsureTableExistsAsync(cancellationToken);

            var result = new List<MenuItem>();

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            var sql = $"SELECT id, article, name, price, is_weighted, full_path, barcodes FROM {TableName}";

            await using var cmd = new NpgsqlCommand(sql, connection);
            await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess, cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var id = reader.GetString(0);
                var article = reader.GetString(1);
                var name = reader.GetString(2);
                var price = reader.GetDecimal(3);
                var isWeighted = reader.GetBoolean(4);
                var fullPath = reader.GetString(5);
                var barcodesRaw = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);

                var barcodes = barcodesRaw.Split(
                        ';',
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

                result.Add(new MenuItem
                {
                    Id = id,
                    Article = article,
                    Name = name,
                    Price = price,
                    IsWeighted = isWeighted,
                    FullPath = fullPath,
                    Barcodes = barcodes
                });
            }

            return result;
        }

        public async Task<MenuItem?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            await EnsureTableExistsAsync(cancellationToken);

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            var sql =
                $"SELECT id, article, name, price, is_weighted, full_path, barcodes FROM {TableName} WHERE id = @id";

            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("id", id);

            await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            var article = reader.GetString(1);
            var name = reader.GetString(2);
            var price = reader.GetDecimal(3);
            var isWeighted = reader.GetBoolean(4);
            var fullPath = reader.GetString(5);
            var barcodesRaw = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);

            var barcodes = barcodesRaw.Split(
                    ';',
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            return new MenuItem
            {
                Id = id,
                Article = article,
                Name = name,
                Price = price,
                IsWeighted = isWeighted,
                FullPath = fullPath,
                Barcodes = barcodes
            };
        }

        private async Task EnsureTableExistsAsync(CancellationToken cancellationToken)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            var sql =
                $"""
             CREATE TABLE IF NOT EXISTS {TableName} (
                 id          TEXT PRIMARY KEY,
                 article     TEXT NOT NULL,
                 name        TEXT NOT NULL,
                 price       NUMERIC(18,2) NOT NULL,
                 is_weighted BOOLEAN NOT NULL,
                 full_path   TEXT NOT NULL,
                 barcodes    TEXT NULL
             );
             """;

            await using var cmd = new NpgsqlCommand(sql, connection);
            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
