// <copyright file="FulfilmentContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The ambient facts the fulfilment services share: the tenant, the user, the clock and the calendar of the tenant, and the
/// document number series.
/// </summary>
/// <param name="sequence">The document number series.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class FulfilmentContext(IDocumentSequence sequence, ITenantProvider tenants, IDateTimeProvider clock, ICurrentUserService currentUser, ITenantCalendar calendar)
{
    /// <summary>
    /// Gets the active tenant.
    /// </summary>
    public Guid? TenantId => tenants.TenantId;

    /// <summary>
    /// Gets the current instant in UTC.
    /// </summary>
    public DateTime UtcNow => clock.UtcNow;

    /// <summary>
    /// Gets the current user, or <see langword="null"/> when anonymous.
    /// </summary>
    public Guid? UserId => currentUser.UserId;

    /// <summary>
    /// Gets today in the calendar of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Today.</returns>
    public Task<DateOnly> TodayAsync(CancellationToken cancellationToken) => calendar.TodayAsync(cancellationToken);

    /// <summary>
    /// Reserves the next number of a document series in a year.
    /// </summary>
    /// <param name="documentType">The document type (see <see cref="DocumentTypes"/>).</param>
    /// <param name="year">The year of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextNumberAsync(string documentType, int year, CancellationToken cancellationToken) =>
        (await sequence.NextAsync(documentType, year, cancellationToken).ConfigureAwait(false)).Number;
}
