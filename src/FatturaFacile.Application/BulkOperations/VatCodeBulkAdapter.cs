// <copyright file="VatCodeBulkAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>VAT codes.</summary>
/// <param name="repository">The codes.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class VatCodeBulkAdapter(IRepository<LedgerVatCode> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkRecordAdapter<LedgerVatCode>(repository, executor, tenant)
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["vat_codes"];

    /// <inheritdoc/>
    public override IReadOnlyList<string> ReferenceSuffixes { get; } = ["VatCodeId"];

    /// <inheritdoc/>
    public override string? Canonical(string column, string? value) =>
        string.Equals(column, "code", StringComparison.Ordinal) || string.Equals(column, "country_iso", StringComparison.Ordinal) ? base.Canonical(column, value)?.ToUpper(CultureInfo.InvariantCulture) : base.Canonical(column, value);

    /// <inheritdoc/>
    protected override Dictionary<string, string?> Read(LedgerVatCode record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new(StringComparer.Ordinal)
        {
            ["code"] = record.Code,
            ["country_iso"] = record.CountryIso,
            ["rate"] = Format(record.Rate),
            ["description"] = record.Description,
            ["nature"] = record.Nature,
            ["is_split_payment"] = Format(record.IsSplitPayment),
            ["is_reverse_charge"] = Format(record.IsReverseCharge),
            ["is_active"] = Format(record.IsActive),
        };
    }

    /// <inheritdoc/>
    protected override Task<LedgerVatCode> NewAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken) =>
        Task.FromResult(new LedgerVatCode(Text(values, "code")!, Text(values, "description"), Text(values, "country_iso")!, Number(values, "rate") ?? 0m));

    /// <inheritdoc/>
    protected override Task ApplyAsync(LedgerVatCode record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        if (Touches(changed, "rate", "description"))
        {
            record.Revise(Text(values, "description"), Number(values, "rate") ?? record.Rate);
        }

        if (Touches(changed, "nature", "is_split_payment", "is_reverse_charge"))
        {
            record.SetTreatment(
                Text(values, "nature"),
                Flag(values, "is_split_payment", record.IsSplitPayment),
                Flag(values, "is_reverse_charge", record.IsReverseCharge),
                record.SssRatePercent,
                record.EstvBox);
        }

        if (Touches(changed, "is_active"))
        {
            record.SetActive(Flag(values, "is_active", record.IsActive));
        }

        return Task.CompletedTask;
    }
}
