// <copyright file="TaxRavvedimentoService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// The ravvedimento operoso (Laravel "RavvedimentoService"): the reduced sanction band of the regime in force on the due date plus the legal
/// interest. Where the interest has no codice tributo of its own it is added to the tax row. The caller saves.
/// </summary>
/// <param name="store">The delegations and the catalogue.</param>
/// <param name="writer">The delegation writer.</param>
/// <param name="rates">The legal interest rates.</param>
/// <param name="tiers">The sanction bands.</param>
/// <param name="calculations">The stored calculations.</param>
public sealed class TaxRavvedimentoService(
    TaxF24Store store,
    TaxF24Writer writer,
    IRepository<TaxLegalInterestRate> rates,
    IRepository<TaxRavvedimentoTierRule> tiers,
    IRepository<TaxRavvedimentoCalculation> calculations)
{
    private const string DefaultPenaltyCode = "8911";

    /// <summary>Computes a ravvedimento.</summary>
    /// <param name="input">The validated input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The simulation.</returns>
    public Task<TaxRavvedimentoSimulationDto> SimulateAsync(TaxRavvedimentoInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return SimulateCoreAsync(input, cancellationToken);
    }

    /// <summary>Computes and adds a calculation.</summary>
    /// <param name="input">The validated input.</param>
    /// <param name="delegationId">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculation.</returns>
    public Task<TaxRavvedimentoCalculation> StoreAsync(TaxRavvedimentoInput input, Guid? delegationId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return StoreCoreAsync(input, delegationId, cancellationToken);
    }

    /// <summary>Appends the tax, penalty and interest rows to an editable delegation.</summary>
    /// <param name="delegationId">The delegation.</param>
    /// <param name="input">The validated input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delegation and its lines.</returns>
    public Task<(TaxF24Delegation F24, IReadOnlyList<TaxF24Line> Lines)> ApplyAsync(Guid delegationId, TaxRavvedimentoInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ApplyCoreAsync(delegationId, input, cancellationToken);
    }

    private async Task<TaxRavvedimentoSimulationDto> SimulateCoreAsync(TaxRavvedimentoInput input, CancellationToken cancellationToken)
    {
        var catalog = await store.CatalogAsync(cancellationToken).ConfigureAwait(false);
        if (!catalog.TryGetValue(input.OriginalTaxCode!, out var entry))
        {
            throw TaxPaymentErrors.TaxCodeUnknown(input.OriginalTaxCode!);
        }

        var due = input.OriginalDueDate!.Value;
        var paid = input.PlannedLatePaymentDate!.Value;
        var amount = Math.Round(input.OriginalTaxAmount!.Value, 2, MidpointRounding.AwayFromZero);
        var delay = paid.DayNumber - due.DayNumber;
        var bands = await tiers.ListAsync(
            r => (r.ViolationFrom == null || r.ViolationFrom <= due) && (r.ViolationTo == null || r.ViolationTo >= due),
            cancellationToken).ConfigureAwait(false);
        if (bands.Count == 0)
        {
            throw TaxPaymentErrors.RavvedimentoNoRegime(due);
        }

        var band = bands.OrderBy(b => b.MinDays).FirstOrDefault(b => delay >= b.MinDays && (b.MaxDays == null || delay <= b.MaxDays))
            ?? throw TaxPaymentErrors.RavvedimentoNoTier(delay);
        var percent = band.PercentPerDay is { } perDay
            ? Math.Round(perDay * delay, 4, MidpointRounding.AwayFromZero)
            : band.FixedPercent ?? 0m;
        var penalty = Math.Round(amount * percent / 100m, 2, MidpointRounding.AwayFromZero);
        var all = await rates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var (interest, years) = TaxLegalInterest.Compute(amount, due, paid, [.. all.OrderBy(r => r.ValidFrom)]);
        return new TaxRavvedimentoSimulationDto
        {
            OriginalTaxCode = input.OriginalTaxCode!,
            OriginalTaxAmount = amount,
            OriginalDueDate = due,
            PlannedLatePaymentDate = paid,
            DelayDaysCount = delay,
            Regime = band.Regime,
            BaseSanctionPercent = band.BaseSanctionPercent,
            RavvedimentoTier = band.Tier,
            TierRuleCode = band.Code,
            ReducedPenaltyPercentage = percent,
            CalculatedPenaltyAmount = penalty,
            PenaltyTaxCode = entry.PenaltyTaxCode ?? DefaultPenaltyCode,
            InterestBreakdownByYear = years,
            CalculatedInterestAmount = interest,
            InterestTaxCode = entry.InterestTaxCode,
            InterestAddedToTax = entry.InterestTaxCode is null,
            TotalToPay = amount + penalty + interest,
        };
    }

    private async Task<TaxRavvedimentoCalculation> StoreCoreAsync(TaxRavvedimentoInput input, Guid? delegationId, CancellationToken cancellationToken)
    {
        var data = await SimulateCoreAsync(input, cancellationToken).ConfigureAwait(false);
        var calculation = new TaxRavvedimentoCalculation
        {
            DelegationId = delegationId,
            OriginalTaxCode = data.OriginalTaxCode,
            OriginalTaxAmount = data.OriginalTaxAmount,
            OriginalDueDate = data.OriginalDueDate,
            PlannedLatePaymentDate = data.PlannedLatePaymentDate,
            DelayDaysCount = data.DelayDaysCount,
            Regime = data.Regime,
            RavvedimentoTier = data.RavvedimentoTier,
            TierRuleCode = data.TierRuleCode,
            ReducedPenaltyPercentage = data.ReducedPenaltyPercentage,
            CalculatedPenaltyAmount = data.CalculatedPenaltyAmount,
            PenaltyTaxCode = data.PenaltyTaxCode,
            InterestBreakdown = JsonSerializer.Serialize(data.InterestBreakdownByYear),
            CalculatedInterestAmount = data.CalculatedInterestAmount,
            InterestTaxCode = data.InterestTaxCode,
            InterestAddedToTax = data.InterestAddedToTax,
        };
        await calculations.AddAsync(calculation, cancellationToken).ConfigureAwait(false);
        return calculation;
    }

    private async Task<(TaxF24Delegation F24, IReadOnlyList<TaxF24Line> Lines)> ApplyCoreAsync(Guid delegationId, TaxRavvedimentoInput input, CancellationToken cancellationToken)
    {
        var f24 = await store.RequireEditableAsync(delegationId, cancellationToken).ConfigureAwait(false);
        var calculation = await StoreCoreAsync(input, f24.Id, cancellationToken).ConfigureAwait(false);
        var catalog = await store.CatalogAsync(cancellationToken).ConfigureAwait(false);
        string SectionOf(string code) => catalog.TryGetValue(code, out var found) ? found.Section : TaxF24Sections.Erario;

        var common = new TaxF24LineInput
        {
            EntityCode = input.EntityCode,
            Installment = input.Installment,
            ReferenceNumber = input.ReferenceNumber,
            ReferenceYear = input.ReferenceYear ?? input.OriginalDueDate!.Value.Year.ToString(System.Globalization.CultureInfo.InvariantCulture),
            RavvedimentoReferenceId = calculation.Id,
            Source = "ravvedimento",
        };
        var current = await store.LinesOfAsync(f24.Id, cancellationToken).ConfigureAwait(false);
        var lines = current.Select(TaxF24Writer.ToInput).ToList();
        var tax = calculation.OriginalTaxAmount + (calculation.InterestAddedToTax ? calculation.CalculatedInterestAmount : 0m);
        lines.Add(common with { Section = SectionOf(calculation.OriginalTaxCode), TaxCode = calculation.OriginalTaxCode, DebitAmount = tax });
        lines.Add(common with { Section = SectionOf(calculation.PenaltyTaxCode), TaxCode = calculation.PenaltyTaxCode, DebitAmount = calculation.CalculatedPenaltyAmount });
        if (!calculation.InterestAddedToTax && calculation.InterestTaxCode is { } interestCode && calculation.CalculatedInterestAmount > 0m)
        {
            lines.Add(common with { Section = SectionOf(interestCode), TaxCode = interestCode, DebitAmount = calculation.CalculatedInterestAmount });
        }

        var rows = await writer.ReplaceAsync(f24.Id, current, lines, cancellationToken).ConfigureAwait(false);
        TaxF24Writer.Total(f24, rows, requestedChannel: null);
        f24.Status = TaxF24Statuses.Draft;
        return (f24, rows);
    }
}
