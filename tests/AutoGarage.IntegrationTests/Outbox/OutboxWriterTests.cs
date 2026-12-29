using AutoGarage.Application.Outbox.Enums;
using AutoGarage.Application.Outbox.Models;
using AutoGarage.Infrastructure.Persistence;
using AutoGarage.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shouldly;
using Testcontainers.PostgreSql;

namespace AutoGarage.IntegrationTests.Outbox;

// Roda contra PostgreSQL real (Testcontainers). O schema vem do modelo EF (EnsureCreatedAsync),
// então as colunas de controle de envio (Sent, Attempts, ...) não existem aqui. Os padrões do banco
// dessas colunas são verificados na migration V000010 do repositório de banco.
public class OutboxWriterTests : IAsyncLifetime
{
    private static readonly DateTime NowUtc = new(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);

    private PostgreSqlContainer _container = null!;
    private string _connectionString = null!;

    public async Task InitializeAsync()
    {
        _container = new PostgreSqlBuilder().WithImage("postgres:15-alpine").Build();
        await _container.StartAsync();
        _connectionString = _container.GetConnectionString();

        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync() => await _container.DisposeAsync();

    [Fact]
    public async Task Add_ShouldPersistMessageAndReadItBack()
    {
        var message = OutboxMessage.Create(OutboxChannel.EMAIL, "ana@autogarage.local", "titulo", "corpo", NowUtc);

        await using (var writeContext = CreateContext())
        {
            await new OutboxWriter(writeContext).Add(message, CancellationToken.None);
            await writeContext.SaveChangesAsync();
        }

        await using var readContext = CreateContext();
        var stored = await readContext.OutboxMessages.AsNoTracking().SingleAsync(m => m.Id == message.Id);

        stored.Recipient.ShouldBe("ana@autogarage.local");
        stored.Subject.ShouldBe("titulo");
        stored.Body.ShouldBe("corpo");
        stored.CreatedAtUtc.ShouldBe(NowUtc);
    }

    [Fact]
    public async Task Add_ShouldStoreChannelAsInteger()
    {
        var message = OutboxMessage.Create(OutboxChannel.EMAIL, "ana@autogarage.local", "titulo", "corpo", NowUtc);

        await using (var writeContext = CreateContext())
        {
            await new OutboxWriter(writeContext).Add(message, CancellationToken.None);
            await writeContext.SaveChangesAsync();
        }

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("SELECT \"Channel\" FROM outbox WHERE \"Id\" = @id", connection);
        command.Parameters.AddWithValue("id", message.Id);
        var channel = (int)(await command.ExecuteScalarAsync())!;

        channel.ShouldBe(1);
    }

    [Fact]
    public async Task Add_WithoutCommit_ShouldNotPersist()
    {
        var message = OutboxMessage.Create(OutboxChannel.EMAIL, "ana@autogarage.local", "titulo", "corpo", NowUtc);

        await using (var writeContext = CreateContext())
        {
            await new OutboxWriter(writeContext).Add(message, CancellationToken.None);
        }

        await using var readContext = CreateContext();
        var count = await readContext.OutboxMessages.CountAsync(m => m.Id == message.Id);

        count.ShouldBe(0);
    }

    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;

        return new AppDbContext(options);
    }
}
