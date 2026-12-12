// <copyright file="TreasuryForecastTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the forecast tests: customer invoices seeded straight into the database.
/// </summary>
public static class TreasuryForecastTestSupport
{
    /// <summary>
    /// Adds a customer invoice with no VAT, so its net and gross totals are the same.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="date">The invoice date.</param>
    /// <param name="dueDate">The due date, if any.</param>
    /// <param name="gross">The gross total.</param>
    /// <param name="type">The invoice type.</param>
    /// <param name="paid">The amount collected already.</param>
    /// <param name="issue">Whether the invoice is issued; a draft otherwise.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The identifier of the invoice.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of a seeded invoice.")]
    public static Task<Guid> AddCustomerInvoiceAsync(
        this ApiFactory factory,
        Guid tenantId,
        Guid customerId,
        string number,
        DateOnly date,
        DateOnly? dueDate,
        decimal gross,
        string type = InvoiceTypes.Standard,
        decimal paid = 0m,
        bool issue = true,
        string currency = "EUR")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(customerId, number, type, date, currency);
            invoice.AssignTenant(tenantId);
            invoice.SetTotals(gross, 0m, gross, 0m, gross);
            invoice.SetDueDate(dueDate);
            if (issue && !invoice.IsProforma)
            {
                invoice.Issue(DateTime.UtcNow, by: null);
            }

            if (paid > 0m)
            {
                invoice.ApplyCollected(paid);
            }

            ctx.Invoices.Add(invoice);
            await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }
}
