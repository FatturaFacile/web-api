// <copyright file="ListTaxF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ListTaxF24Query"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTaxF24QueryHandler(IRepository<TaxF24Delegation> delegations, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListTaxF24Query, GridResult<TaxF24Dto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TaxF24Dto>> Handle(ListTaxF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Date(string? value) =>
        string.IsNullOrEmpty(value) ? null : DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<GridResult<TaxF24Dto>> HandleCoreAsync(ListTaxF24Query request, CancellationToken cancellationToken)
    {
        var query = delegations.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(d => d.Status == status);
        }

        if (!string.IsNullOrEmpty(request.TransmissionChannel))
        {
            var channel = request.TransmissionChannel;
            query = query.Where(d => d.TransmissionChannel == channel);
        }

        if (Date(request.From) is { } from)
        {
            query = query.Where(d => d.PaymentDueDate >= from);
        }

        if (Date(request.To) is { } to)
        {
            query = query.Where(d => d.PaymentDueDate <= to);
        }

        var ordered = query.OrderByDescending(d => d.PaymentDueDate).ThenByDescending(d => d.Reference).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TaxPaymentListings.Delegations, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TaxF24Dto>);
    }
}
