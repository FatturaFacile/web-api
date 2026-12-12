// <copyright file="ListEligibleInstallmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.BillsPortfolio.Common;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>Handles <see cref="ListEligibleInstallmentsQuery"/>.</summary>
/// <param name="portfolio">The open installments.</param>
public sealed class ListEligibleInstallmentsQueryHandler(InstallmentPortfolio portfolio)
    : IRequestHandler<ListEligibleInstallmentsQuery, IReadOnlyList<EligibleInstallmentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EligibleInstallmentDto>> Handle(ListEligibleInstallmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private async Task<IReadOnlyList<EligibleInstallmentDto>> HandleCoreAsync(ListEligibleInstallmentsQuery request, CancellationToken cancellationToken)
    {
        // A customer filter that is not an identifier matches nothing.
        var parsed = Guid.TryParse(request.CustomerId, out var id) ? id : Guid.Empty;
        Guid? customer = string.IsNullOrEmpty(request.CustomerId) ? null : parsed;
        var currency = string.IsNullOrEmpty(request.Currency) ? null : request.Currency;
        var rows = await portfolio.OpenAsync(customer, currency, Day(request.DueFrom), Day(request.DueTo), installmentId: null, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => new EligibleInstallmentDto(
            r.Installment.Id,
            r.Invoice.Id,
            r.Invoice.InvoiceNumber,
            r.Invoice.ContactId,
            r.Installment.Sequence,
            r.Installment.DueDate,
            r.Installment.Amount,
            r.OpenAmount,
            r.Invoice.Currency)).ToList();
    }
}
