// <copyright file="SupplierTermWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Creates and changes the cash-discount agreements (Laravel "SupplierTermService::create", "update" and "attributes"). The
/// terms are given as a percentage and days, or as the text of the payment clause; on an update only the fields that were sent
/// change and the discount falls back to the current one.
/// </summary>
/// <param name="terms">The agreements.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class SupplierTermWriter(IRepository<PayableSupplierTerm> terms, ITenantProvider tenants)
{
    /// <summary>
    /// Creates an agreement.
    /// </summary>
    /// <param name="input">The validated body, which carries the supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked agreement.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The clause carries no discount or the discount is not usable.</exception>
    public Task<PayableSupplierTerm> CreateAsync(SupplierTermInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CreateCoreAsync(input, cancellationToken);
    }

    /// <summary>
    /// Changes an agreement.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="input">The validated body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked agreement.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The agreement does not exist for the tenant.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The clause carries no discount or the discount is not usable.</exception>
    public Task<PayableSupplierTerm> UpdateAsync(Guid id, SupplierTermInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return UpdateCoreAsync(id, input, cancellationToken);
    }

    private static (decimal Percentage, int Days, int? NetDays) Discount(SupplierTermInput input, PayableSupplierTerm? current)
    {
        var clause = PayableInputs.Text(input.Clause.Value);
        var parsed = clause is null ? null : SkontoClauseParser.Parse(clause);
        if (clause is not null && parsed is null && input.SkontoPercentage.Value is null)
        {
            throw PayableErrors.ClauseUnreadable();
        }

        var percentage = input.SkontoPercentage.Value;
        var days = input.SkontoDays.Value;
        var netDays = input.NetDays.Value;
        if (parsed is not null)
        {
            percentage ??= parsed.Percentage;
            days ??= parsed.Days;
            netDays ??= parsed.NetDays;
        }

        if (current is not null)
        {
            percentage ??= current.SkontoPercentage;
            days ??= current.SkontoDays;
            netDays ??= current.NetDays;
        }

        var value = Truncate(percentage ?? 0m);
        return percentage is null || days is null || value is <= 0m or > PayableRuleLimits.SkontoMaxPercentage
            ? throw PayableErrors.SkontoInvalid()
            : (value, days.Value, netDays);
    }

    private static decimal Truncate(decimal value) => Math.Round(value, 2, MidpointRounding.ToZero);

    private static void Describe(PayableSupplierTerm term, SupplierTermInput input, int? netDays)
    {
        term.Describe(
            netDays,
            input.Clause.HasValue ? PayableInputs.Text(input.Clause.Value) : term.Clause,
            input.Reference.HasValue ? PayableInputs.Text(input.Reference.Value) : term.Reference,
            input.ValidFrom.HasValue ? PayableInputs.Day(input.ValidFrom.Value) : term.ValidFrom,
            input.ValidTo.HasValue ? PayableInputs.Day(input.ValidTo.Value) : term.ValidTo,
            input.IsActive.Value ?? term.IsActive,
            input.Notes.HasValue ? PayableInputs.Text(input.Notes.Value) : term.Notes);
    }

    private async Task<PayableSupplierTerm> CreateCoreAsync(SupplierTermInput input, CancellationToken cancellationToken)
    {
        var (percentage, days, netDays) = Discount(input, current: null);
        var term = new PayableSupplierTerm(input.SupplierId.Value!.Value, percentage, days);
        term.AssignTenant(tenants.TenantId);
        Describe(term, input, netDays);
        await terms.AddAsync(term, cancellationToken).ConfigureAwait(false);
        return term;
    }

    private async Task<PayableSupplierTerm> UpdateCoreAsync(Guid id, SupplierTermInput input, CancellationToken cancellationToken)
    {
        var term = await terms.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayableErrors.SupplierTermMissing();
        var (percentage, days, netDays) = Discount(input, term);
        term.SetSkonto(percentage, days);
        Describe(term, input, netDays);
        terms.Update(term);
        return term;
    }
}
