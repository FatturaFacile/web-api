// <copyright file="ListCrmQuoteConfigurationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="ListCrmQuoteConfigurationsQuery"/>.</summary>
/// <param name="quotes">The quotes.</param>
public sealed class ListCrmQuoteConfigurationsQueryHandler(
    IRepository<CrmQuoteConfiguration> quotes)
    : IRequestHandler<ListCrmQuoteConfigurationsQuery, IReadOnlyList<CrmQuoteConfigurationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmQuoteConfigurationDto>> Handle(ListCrmQuoteConfigurationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(CrmQuoteConfiguration quote, ListCrmQuoteConfigurationsQuery request)
    {
        var record = request.Id is null || quote.Id == request.Id;
        var status = string.IsNullOrEmpty(request.Status) || string.Equals(quote.Status, request.Status, StringComparison.Ordinal);
        var opportunity = request.OpportunityId is null || quote.OpportunityId == request.OpportunityId;
        return record && status && opportunity;
    }

    private async Task<IReadOnlyList<CrmQuoteConfigurationDto>> HandleCoreAsync(ListCrmQuoteConfigurationsQuery request, CancellationToken cancellationToken)
    {
        var rows = await quotes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows
            .Where(q => Matches(q, request))
            .OrderByDescending(q => q.CreatedAt)
            .ThenByDescending(q => q.Id)
            .ToList();
        return request.Id is { } id && wanted.Count == 0
            ? throw EntityNotFoundException.For(nameof(CrmQuoteConfiguration), id)
            : [.. wanted.Select(CrmQuoteConfigurationDto.From)];
    }
}
