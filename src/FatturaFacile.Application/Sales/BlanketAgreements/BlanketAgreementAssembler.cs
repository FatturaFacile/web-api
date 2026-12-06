// <copyright file="BlanketAgreementAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Builds the <see cref="BlanketAgreementDto"/> of an agreement with its customer name, its days to expiry and its lines (Laravel
/// "BlanketAgreementResource" with the "customer" and "lines" relations loaded).
/// </summary>
/// <param name="lines">The line store.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BlanketAgreementAssembler(BlanketAgreementLineStore lines, IRepository<Contact> contacts, ITenantCalendar calendar, IMapper mapper)
{
    /// <summary>
    /// Computes the days from today to the end of the validity.
    /// </summary>
    /// <param name="today">Today on the calendar of the company.</param>
    /// <param name="validTo">The last day of validity.</param>
    /// <returns>The days, negative once the validity is over.</returns>
    public static int DaysToExpiry(DateOnly today, DateOnly validTo) => validTo.DayNumber - today.DayNumber;

    /// <summary>
    /// Loads the customer and the lines of an agreement and assembles its DTO.
    /// </summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement with its customer name and lines.</returns>
    public Task<BlanketAgreementDto> AssembleAsync(BlanketAgreement agreement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return AssembleCoreAsync(agreement, cancellationToken);
    }

    /// <summary>
    /// Assembles the DTO of an agreement from already loaded parts.
    /// </summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="rows">The lines, in order, or <see langword="null"/> to leave them out.</param>
    /// <param name="customerName">The name of the customer.</param>
    /// <param name="today">Today on the calendar of the company.</param>
    /// <returns>The DTO of the agreement.</returns>
    public BlanketAgreementDto Assemble(BlanketAgreement agreement, IEnumerable<BlanketAgreementLine>? rows, string? customerName, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return mapper.Map<BlanketAgreementDto>(agreement) with
        {
            CustomerName = customerName,
            DaysToExpiry = DaysToExpiry(today, agreement.ValidTo),
            Lines = rows?.Select(mapper.Map<BlanketAgreementLineDto>).ToList(),
        };
    }

    private async Task<BlanketAgreementDto> AssembleCoreAsync(BlanketAgreement agreement, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(agreement.Id, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(agreement.ContactId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return Assemble(agreement, rows, contact?.CompanyName, today);
    }
}
