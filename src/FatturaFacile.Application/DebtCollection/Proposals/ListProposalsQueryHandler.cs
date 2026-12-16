// <copyright file="ListProposalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>Handles <see cref="ListProposalsQuery"/>.</summary>
/// <param name="builder">The proposal builder.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ListProposalsQueryHandler(ProposalBuilder builder, ITenantCalendar calendar) : IRequestHandler<ListProposalsQuery, ProposalDto>
{
    /// <inheritdoc/>
    public Task<ProposalDto> Handle(ListProposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProposalDto> HandleCoreAsync(ListProposalsQuery request, CancellationToken cancellationToken)
    {
        var asOf = DebtFilterRules.DayOf(request.AsOf.Value) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var filters = new ProposalFilters
        {
            Jurisdiction = request.Jurisdiction.Value,
            Currency = request.Currency.Value,
            CustomerId = DebtFilterRules.Id(request.CustomerId.Value),
            Level = int.TryParse(request.Level.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var level) ? level : null,
            IncludeExcluded = DebtFilterRules.IsTrue(request.IncludeExcluded.Value),
            Search = request.Search.Value,
        };
        return await builder.BuildAsync(filters, asOf, cancellationToken).ConfigureAwait(false);
    }
}
