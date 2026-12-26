// <copyright file="WarehouseBulkAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Warehouses.</summary>
/// <param name="repository">The warehouses.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class WarehouseBulkAdapter(IRepository<Warehouse> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkRecordAdapter<Warehouse>(repository, executor, tenant)
{
    private const string Street = "street";

    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["warehouses"];

    /// <inheritdoc/>
    public override IReadOnlyList<string> ReferenceSuffixes { get; } = ["WarehouseId"];

    /// <inheritdoc/>
    protected override Dictionary<string, string?> Read(Warehouse record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new(StringComparer.Ordinal)
        {
            ["code"] = record.Code,
            ["name"] = record.Name,
            ["address"] = AddressText(record.Address),
            ["city"] = record.City,
            ["postal_code"] = record.PostalCode,
            ["country"] = record.Country,
            ["is_active"] = Format(record.IsActive),
        };
    }

    /// <inheritdoc/>
    protected override async Task<Warehouse> NewAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken)
    {
        var code = Text(values, "code")!.Trim();
        var taken = await Executor.CountAsync(Repository.Query().Where(w => w.Code == code), cancellationToken).ConfigureAwait(false);
        return taken > 0
            ? throw new BusinessRuleViolationException("bulk_code_taken", "The code is already used.")
            : new Warehouse(code, Text(values, "name")!);
    }

    /// <inheritdoc/>
    protected override Task ApplyAsync(Warehouse record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        if (Touches(changed, "code", "name"))
        {
            record.Rename(Text(values, "code")!, Text(values, "name")!);
        }

        if (Touches(changed, "city", "postal_code", "country", "address"))
        {
            var address = record.Address;
            if (Touches(changed, "address"))
            {
                address = Text(values, "address") is { } street
                    ? JsonSerializer.SerializeToElement(new Dictionary<string, string>(StringComparer.Ordinal) { [Street] = street })
                    : null;
            }

            record.SetLocation(Text(values, "city"), Text(values, "postal_code"), Text(values, "country"), address);
        }

        if (Touches(changed, "is_active"))
        {
            record.SetActive(Flag(values, "is_active", record.IsActive));
        }

        return Task.CompletedTask;
    }

    private static string? AddressText(JsonElement? address) => address switch
    {
        { ValueKind: JsonValueKind.Object } value when value.TryGetProperty(Street, out var street) => street.ToString(),
        { ValueKind: JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.String } value => value.ToString(),
        _ => null,
    };
}
