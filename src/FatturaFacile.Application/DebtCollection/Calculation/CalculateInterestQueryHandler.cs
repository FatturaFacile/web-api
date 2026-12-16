// <copyright file="CalculateInterestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Calculation;

/// <summary>
/// Handles <see cref="CalculateInterestQuery"/>: what is owed on an open item (or on an amount typed in) on a date, period by period
/// when the rate changed, so the figure can be explained to the customer (Laravel "CalculationService").
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="contacts">The customers.</param>
/// <param name="jurisdictions">The jurisdiction resolver.</param>
/// <param name="policies">The policy resolver.</param>
/// <param name="rates">The rate resolver.</param>
/// <param name="posted">The interest already charged through notices.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class CalculateInterestQueryHandler(
    IRepository<ReceivableOpenItem> items,
    IRepository<Contact> contacts,
    DebtJurisdictionResolver jurisdictions,
    PolicyResolver policies,
    InterestRateResolver rates,
    IPostedInterestSource posted,
    ITenantCalendar calendar)
    : IRequestHandler<CalculateInterestQuery, InterestCalculationDto>
{
    /// <inheritdoc/>
    public Task<InterestCalculationDto> Handle(CalculateInterestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InterestCalculationDto> HandleCoreAsync(CalculateInterestQuery request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var companyCountry = await jurisdictions.CompanyCountryAsync(cancellationToken).ConfigureAwait(false);
        var alreadyPosted = 0m;
        Guid? customerId = null;
        decimal principal;
        DateOnly dueDate;
        string currency;
        string jurisdiction;
        if (request.ReceivableItemId.Value is { } itemId)
        {
            var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.ReceivableNotFound();
            var contact = await contacts.GetByIdAsync(item.CustomerId, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.CustomerNotFound();
            principal = item.OpenAmount;
            dueDate = item.DueDate;
            currency = item.Currency;
            jurisdiction = DebtJurisdictionResolver.Of(contact.Country, companyCountry);
            alreadyPosted = await posted.PostedAsync(item.Id, cancellationToken).ConfigureAwait(false);
            customerId = item.CustomerId;
        }
        else
        {
            principal = request.Amount.Value!.Value;
            dueDate = request.DueDate.Value!.Value;
            currency = request.Currency.Value ?? "EUR";
            jurisdiction = request.Jurisdiction.Value ?? (string.Equals(companyCountry, "CH", StringComparison.Ordinal) ? DebtJurisdictions.Switzerland : DebtJurisdictions.Italy);
        }

        var resolved = await policies.ResolveAsync(jurisdiction, currency, customerId, cancellationToken).ConfigureAwait(false)
            ?? await policies.AnyAsync(jurisdiction, cancellationToken).ConfigureAwait(false)
            ?? throw DebtCollectionErrors.NoPolicy();
        var periods = await rates.PeriodsAsync(jurisdiction, cancellationToken).ConfigureAwait(false);
        var result = InterestCalculator.Calculate(InterestCalculator.Round2(principal), dueDate, asOf, resolved.Policy.InterestBasis, periods, resolved.Policy.ContractualRatePercent);
        var interest = result.Interest - alreadyPosted;
        interest = interest < 0m ? 0m : InterestCalculator.Round2(interest);
        var level = request.Level.Value is { } wanted ? resolved.Levels.FirstOrDefault(l => l.Level == wanted) : null;
        var fee = level is null ? 0m : InterestCalculator.Round2(level.FeeAmount);
        return new InterestCalculationDto
        {
            Principal = InterestCalculator.Round2(principal),
            Interest = interest,
            Fee = fee,
            Total = InterestCalculator.Round2(principal + interest + fee),
            InterestDays = result.Days,
            RatePercent = result.RatePercent,
            Basis = result.Basis,
            AlreadyPosted = InterestCalculator.Round2(alreadyPosted),
            Segments = result.Segments,
        };
    }
}
