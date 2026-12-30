// <copyright file="PaymentTermBulkAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Payment terms.</summary>
/// <param name="repository">The terms.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class PaymentTermBulkAdapter(IRepository<PaymentTerm> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkRecordAdapter<PaymentTerm>(repository, executor, tenant)
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["payment_terms"];

    /// <inheritdoc/>
    public override IReadOnlyList<string> ReferenceSuffixes { get; } = ["PaymentTermId"];

    /// <inheritdoc/>
    protected override string? Label(PaymentTerm record) => record?.Code;

    /// <inheritdoc/>
    protected override Dictionary<string, string?> Read(PaymentTerm record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new(StringComparer.Ordinal)
        {
            ["code"] = record.Code,
            ["name"] = record.Name,
            ["days"] = Format(record.Days),
            ["end_of_month"] = Format(record.EndOfMonth),
            ["discount_percent"] = Format(record.DiscountPercent),
            ["discount_days"] = Format(record.DiscountDays),
        };
    }

    /// <inheritdoc/>
    protected override Task<PaymentTerm> NewAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken) =>
        Task.FromResult(new PaymentTerm(Text(values, "code")!, Text(values, "name")!));

    /// <inheritdoc/>
    protected override Task ApplyAsync(PaymentTerm record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        if (Touches(changed, "code"))
        {
            record.Recode(Text(values, "code")!);
        }

        if (Touches(changed, "name"))
        {
            record.Rename(Text(values, "name")!);
        }

        if (Touches(changed, "days"))
        {
            record.ChangeDays((int?)Number(values, "days"));
        }

        if (Touches(changed, "end_of_month"))
        {
            record.SetEndOfMonth(Flag(values, "end_of_month", record.EndOfMonth));
        }

        if (Touches(changed, "discount_percent", "discount_days"))
        {
            var percent = Number(values, "discount_percent");
            var days = (int?)Number(values, "discount_days");
            record.SetDiscount(percent == 0m && days is null ? null : percent, days);
        }

        return Task.CompletedTask;
    }
}
