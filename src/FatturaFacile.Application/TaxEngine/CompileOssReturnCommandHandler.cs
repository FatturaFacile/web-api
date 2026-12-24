// <copyright file="CompileOssReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>
/// Handles <see cref="CompileOssReturnCommand"/>: groups the ledger lines of the quarter by Member State of consumption, category and rate.
/// Compiling again rebuilds a return that was not submitted.
/// </summary>
/// <param name="returns">The returns.</param>
/// <param name="lines">The lines.</param>
/// <param name="transactions">The ledger.</param>
/// <param name="tracker">The settings.</param>
/// <param name="store">The store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompileOssReturnCommandHandler(
    IRepository<TaxEngineOssReturn> returns,
    IRepository<TaxEngineOssReturnLine> lines,
    IRepository<TaxEngineTransaction> transactions,
    TaxThresholdTracker tracker,
    OssReturnStore store,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CompileOssReturnCommand, OssReturnDto>
{
    /// <inheritdoc/>
    public Task<OssReturnDto> Handle(CompileOssReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OssReturnDto> HandleCoreAsync(CompileOssReturnCommand request, CancellationToken cancellationToken)
    {
        var scheme = request.RegimeType!;
        var period = request.QuarterPeriod!;
        var year = int.Parse(period.AsSpan(0, 4), CultureInfo.InvariantCulture);
        var quarter = period[^1] - '0';
        var start = new DateOnly(year, ((quarter - 1) * 3) + 1, 1);
        var end = start.AddMonths(3).AddDays(-1);
        var regime = string.Equals(scheme, OssRegimeTypes.Ioss, StringComparison.Ordinal) ? TaxRegimes.Ioss : TaxRegimes.OssUnion;

        var found = await returns.ListAsync(r => r.RegimeType == scheme && r.QuarterPeriod == period, cancellationToken).ConfigureAwait(false);
        var row = found.Count > 0 ? found[0] : null;
        if (row is not null && string.Equals(row.Status, OssReturnStatuses.Submitted, StringComparison.Ordinal))
        {
            throw TaxEngineErrors.ReturnLocked();
        }

        if (row is null)
        {
            var settings = await tracker.SettingsAsync(cancellationToken).ConfigureAwait(false);
            row = new TaxEngineOssReturn
            {
                RegimeType = scheme,
                QuarterPeriod = period,
                PeriodStartDate = start,
                PeriodEndDate = end,
                MemberStateOfIdentification = settings.FiscalCountry,
            };
            await returns.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            returns.Update(row);
            foreach (var line in await store.LinesAsync(row.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(line);
            }
        }

        var returnId = row.Id;
        var released = await transactions.ListAsync(t => t.OssReturnId == returnId, cancellationToken).ConfigureAwait(false);
        var open = await transactions
            .ListAsync(t => t.OssReturnId == null && t.Regime == regime && t.SupplyDate >= start && t.SupplyDate <= end, cancellationToken)
            .ConfigureAwait(false);
        var ledger = released.Concat(open);
        var declared = new List<TaxEngineTransaction>();
        foreach (var transaction in ledger)
        {
            var include = string.Equals(transaction.Regime, regime, StringComparison.Ordinal) && transaction.SupplyDate >= start && transaction.SupplyDate <= end;
            transaction.OssReturnId = include ? returnId : null;
            transactions.Update(transaction);
            if (include)
            {
                declared.Add(transaction);
            }
        }

        var built = declared
            .GroupBy(t => (t.ShipToCountry, Category: t.TaxCategory ?? TaxCategories.Standard, t.VatRate))
            .Select(g => new TaxEngineOssReturnLine
            {
                OssReturnId = returnId,
                CountryIso2 = g.Key.ShipToCountry,
                TaxCategory = g.Key.Category,
                VatRateApplied = g.Key.VatRate,
                TaxableBaseEur = g.Sum(t => t.NetAmountEur),
                VatAmountEur = g.Sum(t => t.VatAmountEur),
                InvoiceCount = g.Select(t => t.DocumentNumber).Distinct(StringComparer.Ordinal).Count(),
            })
            .ToList();
        foreach (var line in built)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        row.TotalTaxableBaseEur = built.Sum(l => l.TaxableBaseEur);
        row.TotalOssVatPayableEur = built.Sum(l => l.VatAmountEur);
        row.TransactionCount = declared.Count;
        row.Status = built.Count == 0 ? OssReturnStatuses.Draft : OssReturnStatuses.Validated;
        row.ExportedXmlFileId = null;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(row, built);
    }
}
