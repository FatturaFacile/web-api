// <copyright file="IContactLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// The receivables data of the contacts (Laravel "ContactInsights" and "Customer360" services): invoices and
/// payments. Invoicing is not migrated yet, so the default implementation reports nothing; replace it when the
/// invoices land.
/// </summary>
public interface IContactLedger
{
    /// <summary>
    /// Gets the receivables totals of a set of contacts.
    /// </summary>
    /// <param name="contactIds">The contacts (a customer group sums every member).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals.</returns>
    public Task<ContactFinancialTotals> GetTotalsAsync(IReadOnlyCollection<Guid> contactIds, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the movements of the account statement of a contact up to a date.
    /// </summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="asOf">The last day included.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements, oldest first.</returns>
    public Task<IReadOnlyList<ContactStatementLine>> GetStatementAsync(Guid contactId, DateTime asOf, CancellationToken cancellationToken);
}
