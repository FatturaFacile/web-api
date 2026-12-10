// <copyright file="EfTenantDataArchive.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable CA2100, SCS0002, S2077, EF1002 // The SQL is made of identifiers of the EF model, quoted; every value is a parameter.
#pragma warning disable IDE0046, IDE0072, IDISP001, IDISP004, RCS1261, S1067 // Plumbing over ADO.NET and System.Text.Json structs: readability over the suggested forms.

using System.Data.Common;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// Exports the rows of a tenant from the database model into a signed ZIP and replaces them from one (Laravel "TenantBackupService"
/// and "TenantRestoreService"). The tables, their order and the columns come from the EF model; the rows are read and written as
/// they are stored, with parameters, so the archive restores on the database it was made on whatever the provider is.
/// </summary>
/// <param name="context">The database context.</param>
/// <param name="protector">The archive protector.</param>
/// <param name="clock">The clock.</param>
public sealed class EfTenantDataArchive(ApplicationDbContext context, IBackupArchiveProtector protector, IDateTimeProvider clock) : ITenantDataArchive
{
    /// <summary>The version of the archive format.</summary>
    public const int FormatVersion = 1;

    /// <summary>The name of the data file of an archive.</summary>
    public const string DataEntry = "data.json";

    /// <summary>The name of the manifest of an archive.</summary>
    public const string ManifestEntry = "manifest.json";

    /// <summary>The name of the signature of the manifest of an archive.</summary>
    public const string SignatureEntry = "manifest.sig";

    private const long MaxEntryBytes = 512L * 1024 * 1024;

    private static readonly JsonSerializerOptions ManifestOptions = new() { WriteIndented = true };

    private bool IsNpgsql => context.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true;

    private bool IsSqlite => context.Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true;

    /// <inheritdoc/>
    public Task<byte[]> CreateAsync(Guid tenantId, CancellationToken cancellationToken) => CreateCoreAsync(tenantId, cancellationToken);

    /// <inheritdoc/>
    public Task InspectAsync(Guid tenantId, ReadOnlyMemory<byte> archive, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var content = Load(tenantId, archive, Plans());
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<TenantRestoreSummary> RestoreAsync(Guid tenantId, ReadOnlyMemory<byte> archive, CancellationToken cancellationToken) =>
        RestoreCoreAsync(tenantId, archive, cancellationToken);

    private static void AddEntry(ZipArchive zip, string name, byte[] content)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using var stream = entry.Open();
        stream.Write(content);
    }

    private static byte[]? ReadEntry(ZipArchive zip, string name)
    {
        var entry = zip.GetEntry(name);
        if (entry is null)
        {
            return null;
        }

        if (entry.Length > MaxEntryBytes)
        {
            throw BackupErrors.Unreadable();
        }

        using var stream = entry.Open();
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }

    private static void AddParameter(DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        _ = command.Parameters.Add(parameter);
    }

    private static string ParameterName(int index) => "@p" + index.ToString(CultureInfo.InvariantCulture);

    private static string ColumnList(IEnumerable<string> columns) => string.Join(", ", columns.Select(TenantTablePlanner.Quote));

    private static Guid? CellGuid(JsonElement cell)
    {
        var text = cell.ValueKind switch
        {
            JsonValueKind.String => cell.GetString(),
            JsonValueKind.Object when cell.TryGetProperty("g", out var tagged) && tagged.ValueKind == JsonValueKind.String => tagged.GetString(),
            _ => null,
        };
        return Guid.TryParse(text, out var guid) ? guid : null;
    }

    private static bool IsTextType(string storeType) =>
        storeType.StartsWith("text", StringComparison.OrdinalIgnoreCase)
        || storeType.StartsWith("character", StringComparison.OrdinalIgnoreCase)
        || storeType.StartsWith("varchar", StringComparison.OrdinalIgnoreCase)
        || storeType.StartsWith("citext", StringComparison.OrdinalIgnoreCase);

    private static TenantArchiveManifest ParseManifest(string text)
    {
        TenantArchiveManifest? manifest;
        try
        {
            manifest = JsonSerializer.Deserialize<TenantArchiveManifest>(text);
        }
        catch (JsonException)
        {
            throw BackupErrors.BadManifest();
        }

        return manifest is { FormatVersion: FormatVersion, Tables: not null, DataSha256.Length: > 0 } ? manifest : throw BackupErrors.BadManifest();
    }

    private static TenantArchiveContent ParseData(Guid tenantId, byte[] data, TenantArchiveManifest manifest, IReadOnlyList<TenantTablePlan> plans)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(data);
        }
        catch (JsonException)
        {
            throw BackupErrors.BadData();
        }

        try
        {
            if (document.RootElement.ValueKind != JsonValueKind.Object
                || !document.RootElement.TryGetProperty("tables", out var tablesElement)
                || tablesElement.ValueKind != JsonValueKind.Object)
            {
                throw BackupErrors.BadData();
            }

            var byName = plans.ToDictionary(p => p.Name, StringComparer.Ordinal);
            var tables = new Dictionary<string, TenantArchiveTable>(StringComparer.Ordinal);
            foreach (var property in tablesElement.EnumerateObject())
            {
                var plan = byName.GetValueOrDefault(property.Name)
                    ?? throw BackupErrors.UnknownTableRefused(property.Name);
                tables[property.Name] = ParseTable(property.Value, plan, tenantId);
            }

            var expected = manifest.Tables!;
            if (expected.Count != tables.Count || tables.Any(t => !expected.TryGetValue(t.Key, out var count) || count != t.Value.Rows.Count))
            {
                throw BackupErrors.BadCounts();
            }

            return new TenantArchiveContent(document, tables);
        }
        catch
        {
            document.Dispose();
            throw;
        }
    }

    private static TenantArchiveTable ParseTable(JsonElement element, TenantTablePlan plan, Guid tenantId)
    {
        if (element.ValueKind != JsonValueKind.Object
            || !element.TryGetProperty("columns", out var columnsElement) || columnsElement.ValueKind != JsonValueKind.Array
            || !element.TryGetProperty("rows", out var rowsElement) || rowsElement.ValueKind != JsonValueKind.Array)
        {
            throw BackupErrors.BadData();
        }

        var allowed = plan.Columns.Select(c => c.Name).ToHashSet(StringComparer.Ordinal);
        var columns = new List<string>();
        foreach (var column in columnsElement.EnumerateArray())
        {
            var name = column.ValueKind == JsonValueKind.String ? column.GetString() : null;
            if (name is null || !allowed.Contains(name) || columns.Contains(name, StringComparer.Ordinal))
            {
                throw BackupErrors.BadData();
            }

            columns.Add(name);
        }

        var tenantIndex = plan.TenantColumn is null ? -1 : columns.IndexOf(plan.TenantColumn);
        var rows = new List<JsonElement>();
        foreach (var row in rowsElement.EnumerateArray())
        {
            if (row.ValueKind != JsonValueKind.Array || row.GetArrayLength() != columns.Count)
            {
                throw BackupErrors.BadData();
            }

            if (tenantIndex >= 0 && CellGuid(row[tenantIndex]) != tenantId)
            {
                throw BackupErrors.ForeignReferenceRefused(plan.Name, plan.TenantColumn);
            }

            rows.Add(row);
        }

        return new TenantArchiveTable(columns, rows);
    }

    private IReadOnlyList<TenantTablePlan> Plans() => TenantTablePlanner.Build(context.Model.GetRelationalModel());

    private TenantArchiveContent Load(Guid tenantId, ReadOnlyMemory<byte> archive, IReadOnlyList<TenantTablePlan> plans)
    {
        ZipArchive zip;
        try
        {
            zip = new ZipArchive(new MemoryStream(archive.ToArray()), ZipArchiveMode.Read);
        }
        catch (InvalidDataException)
        {
            throw BackupErrors.Unreadable();
        }

        using (zip)
        {
            var manifestBytes = ReadEntry(zip, ManifestEntry) ?? throw BackupErrors.NoManifest();
            var signature = ReadEntry(zip, SignatureEntry) ?? throw BackupErrors.NoSignature();
            var manifestText = Encoding.UTF8.GetString(manifestBytes);
            if (!protector.Verify(manifestText, Encoding.UTF8.GetString(signature)))
            {
                throw BackupErrors.BadSignature();
            }

            var manifest = ParseManifest(manifestText);
            if (!Guid.TryParse(manifest.TenantId, out var owner) || owner != tenantId)
            {
                throw BackupErrors.OtherTenant();
            }

            var data = ReadEntry(zip, DataEntry) ?? throw BackupErrors.NoData();
            if (!string.Equals(Convert.ToHexStringLower(SHA256.HashData(data)), manifest.DataSha256, StringComparison.OrdinalIgnoreCase))
            {
                throw BackupErrors.BadChecksum();
            }

            return ParseData(tenantId, data, manifest, plans);
        }
    }

    private string Placeholder(string parameter, string storeType) =>
        IsNpgsql && !IsTextType(storeType) ? $"CAST({parameter} AS {storeType})" : parameter;

    private async Task<byte[]> CreateCoreAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var plans = Plans();
        var counts = new SortedDictionary<string, int>(StringComparer.Ordinal);
        byte[] data;
        await context.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using var buffer = new MemoryStream();
            await using (var writer = new Utf8JsonWriter(buffer))
            {
                writer.WriteStartObject();
                writer.WriteStartObject("tables");
                foreach (var plan in plans)
                {
                    counts[plan.Name] = await WriteTableAsync(writer, plan, tenantId, cancellationToken).ConfigureAwait(false);
                }

                writer.WriteEndObject();
                writer.WriteEndObject();
            }

            data = buffer.ToArray();
        }
        finally
        {
            await context.Database.CloseConnectionAsync().ConfigureAwait(false);
        }

        var manifest = JsonSerializer.Serialize(
            new TenantArchiveManifest
            {
                FormatVersion = FormatVersion,
                TenantId = tenantId.ToString("D"),
                GeneratedAt = clock.UtcNow.ToString("O", CultureInfo.InvariantCulture),
                Tables = new Dictionary<string, int>(counts, StringComparer.Ordinal),
                Files = [],
                DataSha256 = Convert.ToHexStringLower(SHA256.HashData(data)),
            },
            ManifestOptions);
        await using var output = new MemoryStream();
        await using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            AddEntry(zip, DataEntry, data);
            AddEntry(zip, ManifestEntry, Encoding.UTF8.GetBytes(manifest));
            AddEntry(zip, SignatureEntry, Encoding.UTF8.GetBytes(protector.Sign(manifest)));
        }

        return output.ToArray();
    }

    private async Task<int> WriteTableAsync(Utf8JsonWriter writer, TenantTablePlan plan, Guid tenantId, CancellationToken cancellationToken)
    {
        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.Transaction = context.Database.CurrentTransaction?.GetDbTransaction();
        command.CommandText = $"SELECT {ColumnList(plan.Columns.Select(c => c.Name))} FROM {plan.QualifiedName} WHERE {plan.Predicate}";
        AddParameter(command, "@tenant", tenantId);
        writer.WriteStartObject(plan.Name);
        writer.WriteStartArray("columns");
        foreach (var column in plan.Columns)
        {
            writer.WriteStringValue(column.Name);
        }

        writer.WriteEndArray();
        writer.WriteStartArray("rows");
        var rows = 0;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
        {
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                writer.WriteStartArray();
                for (var i = 0; i < plan.Columns.Count; i++)
                {
                    ArchiveValueCodec.Write(writer, reader.GetValue(i));
                }

                writer.WriteEndArray();
                rows++;
            }
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
        return rows;
    }

    private async Task<TenantRestoreSummary> RestoreCoreAsync(Guid tenantId, ReadOnlyMemory<byte> archive, CancellationToken cancellationToken)
    {
        var plans = Plans();
        using var content = Load(tenantId, archive, plans);
        var own = context.Database.CurrentTransaction is null;
        var transaction = context.Database.CurrentTransaction ?? await context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (IsSqlite)
            {
                await ExecuteAsync("PRAGMA defer_foreign_keys = ON", tenantId: null, cancellationToken).ConfigureAwait(false);
            }

            foreach (var plan in plans.Reverse())
            {
                await ExecuteAsync($"DELETE FROM {plan.QualifiedName} WHERE {plan.Predicate}", tenantId, cancellationToken).ConfigureAwait(false);
            }

            var tables = 0;
            var rows = 0;
            foreach (var plan in plans.Where(p => content.Tables.ContainsKey(p.Name)))
            {
                rows += await InsertAsync(plan, content.Tables[plan.Name], cancellationToken).ConfigureAwait(false);
                tables++;
            }

            if (own)
            {
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }

            return new TenantRestoreSummary(tables, rows, SkippedRows: 0, Files: 0, Recalculated: 0, SafetyBackupId: null);
        }
        finally
        {
            if (own)
            {
                await transaction.DisposeAsync().ConfigureAwait(false);
            }
        }
    }

    private async Task ExecuteAsync(string sql, Guid? tenantId, CancellationToken cancellationToken)
    {
        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.Transaction = context.Database.CurrentTransaction?.GetDbTransaction();
        command.CommandText = sql;
        if (tenantId is { } tenant)
        {
            AddParameter(command, "@tenant", tenant);
        }

        _ = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<int> InsertAsync(TenantTablePlan plan, TenantArchiveTable table, CancellationToken cancellationToken)
    {
        if (table.Rows.Count == 0)
        {
            return 0;
        }

        var storeTypes = plan.Columns.ToDictionary(c => c.Name, c => c.StoreType, StringComparer.Ordinal);
        var placeholders = table.Columns.Select((name, index) => Placeholder(ParameterName(index), storeTypes[name]));
        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.Transaction = context.Database.CurrentTransaction?.GetDbTransaction();
        command.CommandText = $"INSERT INTO {plan.QualifiedName} ({ColumnList(table.Columns)}) VALUES ({string.Join(", ", placeholders)})";
        for (var i = 0; i < table.Columns.Count; i++)
        {
            AddParameter(command, ParameterName(i), value: null);
        }

        var rows = plan.SelfReference is { } reference ? TenantRowOrdering.OrderBySelfReference(table, reference) : table.Rows;
        foreach (var row in rows)
        {
            for (var i = 0; i < table.Columns.Count; i++)
            {
                command.Parameters[i].Value = ArchiveValueCodec.Read(row[i]);
            }

            _ = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        return rows.Count;
    }
}
