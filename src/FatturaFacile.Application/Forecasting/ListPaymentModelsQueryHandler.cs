// <copyright file="ListPaymentModelsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Handles <see cref="ListPaymentModelsQuery"/>.</summary>
/// <param name="models">The payment models.</param>
/// <param name="collections">The expected collections.</param>
/// <param name="ledger">The ledgers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPaymentModelsQueryHandler(
    IRepository<CustomerPaymentModel> models,
    IRepository<InvoiceExpectedCollection> collections,
    ForecastingLedgerReader ledger,
    IMapper mapper) : IRequestHandler<ListPaymentModelsQuery, IReadOnlyList<PaymentBehaviorDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PaymentBehaviorDto>> Handle(ListPaymentModelsQuery request, CancellationToken cancellationToken)
    {
        var rows = await models.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var expected = await collections.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var numbers = await ledger.InvoiceNumbersAsync(expected.Select(c => c.InvoiceId), cancellationToken).ConfigureAwait(false);
        var names = await ledger.CustomerNamesAsync(rows.Select(m => m.CustomerId), cancellationToken).ConfigureAwait(false);
        var byCustomer = expected.OrderBy(c => c.ExpectedCollectionDate).ThenBy(c => c.InvoiceId).ToLookup(c => c.CustomerId);
        return rows
            .OrderByDescending(m => PaymentRiskTiers.Severity(m.PaymentRiskTier))
            .ThenByDescending(m => m.PredictedCollectionDateOffsetDays)
            .ThenBy(m => m.CustomerId)
            .Select(m => mapper.Map<PaymentBehaviorDto>(m) with
            {
                CustomerName = names.GetValueOrDefault(m.CustomerId),
                OpenInvoices = byCustomer[m.CustomerId].Select(c => new OpenInvoiceForecastDto
                {
                    InvoiceId = c.InvoiceId,
                    InvoiceNumber = numbers.GetValueOrDefault(c.InvoiceId),
                    DueDate = ForecastingDates.Iso(c.DueDate),
                    ExpectedCollectionDate = ForecastingDates.Iso(c.ExpectedCollectionDate),
                    OpenAmount = c.OpenAmount,
                }).ToList(),
            }).ToList();
    }
}
