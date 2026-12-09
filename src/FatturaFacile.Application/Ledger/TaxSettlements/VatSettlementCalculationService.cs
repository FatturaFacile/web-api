// <copyright file="VatSettlementCalculationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Calculates the VAT settlement of a period (Laravel "VatSettlementService::calculate"): it resolves the period, reads the ledger lines
/// of the VAT accounts, finds the settlement before and stores the figures. A settlement that is posted already is not calculated
/// again. The caller saves the changes.
/// </summary>
/// <param name="settlements">The settlement repository.</param>
/// <param name="settings">The VAT settings repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="reader">The VAT ledger reader.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="actor">The acting user.</param>
/// <param name="vatAccounts">The accounts the VAT is read from.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the calculation: the settings, the ledger lines, the calendar and the settlements it reads and writes.")]
public sealed class VatSettlementCalculationService(
    IRepository<VatSettlement> settlements,
    IRepository<VatTaxSetting> settings,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    StatementCalendar calendar,
    VatLedgerReader reader,
    AccountingCurrency currency,
    ClosingActor actor,
    VatAccountResolver vatAccounts)
{
    private const string DefaultCountry = "IT";
    private const string SwissCountry = "CH";

    /// <summary>
    /// Parses the VAT account identifiers of the settings; an identifier that is not a UUID is ignored.
    /// </summary>
    /// <param name="ids">The identifiers as text.</param>
    /// <returns>The identifiers.</returns>
    public static IReadOnlyList<Guid> AccountIds(IReadOnlyList<string> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return [.. ids.Select(id => Guid.TryParse(id, out var parsed) ? parsed : Guid.Empty).Where(id => id != Guid.Empty).Distinct()];
    }

    /// <summary>
    /// Calculates the settlement of the period of the command and adds or updates it.
    /// </summary>
    /// <param name="command">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The fiscal period does not exist.</exception>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The settlement of the period is posted already.</exception>
    public Task<VatSettlement> CalculateAsync(CalculateTaxSettlementCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CalculateCoreAsync(command, cancellationToken);
    }

    /// <summary>
    /// Calculates the settlement of a calendar period without storing anything (the preview of the period settlements).
    /// </summary>
    /// <param name="periodType">The periodicity (monthly, quarterly or semiannual).</param>
    /// <param name="year">The year.</param>
    /// <param name="period">The number of the month, quarter or half.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculated settlement, which is not saved, with the VAT basis of the jurisdiction.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The number of the period does not exist for the periodicity.</exception>
    public Task<VatPeriodCalculation> PreviewAsync(string periodType, int year, int period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(periodType);
        return PreviewCoreAsync(periodType, year, period, cancellationToken);
    }

    private async Task<VatPeriodCalculation> PreviewCoreAsync(string periodType, int year, int period, CancellationToken cancellationToken)
    {
        var values = await ValuesAsync(cancellationToken).ConfigureAwait(false);
        var range = VatPeriodRange.Calendar(periodType, year, period)
            ?? throw TaxSettlementErrors.Refuse("period", "The period is not valid for the periodicity.");
        var country = await CountryAsync(cancellationToken).ConfigureAwait(false);
        var figures = await FiguresAsync(range, values, country, cancellationToken).ConfigureAwait(false);
        var settlement = new VatSettlement(range.PeriodType, range.Year, range.Period, range.From, range.To, country, await currency.CodeAsync(cancellationToken).ConfigureAwait(false), fiscalPeriodId: null);
        settlement.ApplyCalculation(figures, actor.Id);
        return new VatPeriodCalculation(settlement, string.Equals(country, SwissCountry, StringComparison.Ordinal) ? values.MwstBasis : null);
    }

    private async Task<VatTaxSettingValues> ValuesAsync(CancellationToken cancellationToken)
    {
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return (setting ?? new VatTaxSetting()).ToValues();
    }

    private async Task<VatSettlementFigures> FiguresAsync(VatPeriodRange range, VatTaxSettingValues values, string country, CancellationToken cancellationToken)
    {
        values = await vatAccounts.EffectiveAsync(values, country, cancellationToken).ConfigureAwait(false);
        var outputRows = await reader.RowsAsync(AccountIds(values.OutputVatAccountIds), range.From, range.To, cancellationToken).ConfigureAwait(false);
        var inputRows = await reader.RowsAsync(AccountIds(values.InputVatAccountIds), range.From, range.To, cancellationToken).ConfigureAwait(false);
        var from = range.From;
        var previous = (await settlements.ListAsync(s => s.PeriodType == range.PeriodType && s.PeriodTo < from, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(s => s.PeriodTo)
            .FirstOrDefault();
        return VatSettlementCalculator.Calculate(new VatCalculationInput(range, country, values, outputRows, inputRows, previous));
    }

    private async Task<VatSettlement> CalculateCoreAsync(CalculateTaxSettlementCommand command, CancellationToken cancellationToken)
    {
        var values = await ValuesAsync(cancellationToken).ConfigureAwait(false);
        var periodType = command.PeriodType ?? values.Periodicity ?? VatPeriodicities.Monthly;
        FiscalPeriod? fiscal = null;
        VatPeriodRange range;
        if (command.FiscalPeriodId is { } fiscalId)
        {
            fiscal = await calendar.PeriodAsync(fiscalId, cancellationToken).ConfigureAwait(false);
            range = VatPeriodRange.FromFiscalPeriod(periodType, fiscal);
        }
        else
        {
            range = VatPeriodRange.Calendar(periodType, command.Year.GetValueOrDefault(), command.Period.GetValueOrDefault())
                ?? throw TaxSettlementErrors.Refuse("period", "The period is not valid for the periodicity.");
        }

        var existing = (await settlements.ListAsync(s => s.PeriodType == range.PeriodType && s.Year == range.Year && s.Period == range.Period, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null && !string.Equals(existing.Status, VatSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            throw TaxSettlementErrors.Refuse("period", "The VAT settlement of this period is posted already.");
        }

        var country = await CountryAsync(cancellationToken).ConfigureAwait(false);
        var figures = await FiguresAsync(range, values, country, cancellationToken).ConfigureAwait(false);
        var settlement = existing ?? new VatSettlement(range.PeriodType, range.Year, range.Period, range.From, range.To, country, await currency.CodeAsync(cancellationToken).ConfigureAwait(false), fiscal?.Id);
        settlement.ApplyCalculation(figures, actor.Id);
        if (existing is null)
        {
            await settlements.AddAsync(settlement, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settlements.Update(settlement);
        }

        return settlement;
    }

    private async Task<string> CountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var country = tenant?.Country;
        return string.IsNullOrWhiteSpace(country) || country.Length < VatSettlement.CountryLength
            ? DefaultCountry
            : country[..VatSettlement.CountryLength].ToUpperInvariant();
    }
}
