// <copyright file="QuoteDiscountListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BillsPortfolio;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="QuoteDiscountListQuery"/>.</summary>
/// <param name="planner">The planner.</param>
/// <param name="castelletto">The castelletto.</param>
/// <param name="mapper">The mapper.</param>
public sealed class QuoteDiscountListQueryHandler(DiscountListPlanner planner, CastellettoReader castelletto, IMapper mapper)
    : IRequestHandler<QuoteDiscountListQuery, ListQuoteDto>
{
    /// <inheritdoc/>
    public Task<ListQuoteDto> Handle(QuoteDiscountListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ListQuoteDto> HandleCoreAsync(QuoteDiscountListQuery request, CancellationToken cancellationToken)
    {
        var plan = await planner.PlanAsync(request.Body, request.Body.ListType.Value!, reserve: false, cancellationToken).ConfigureAwait(false);
        var bank = await castelletto.BankAsync(plan.BankAccountId, cancellationToken).ConfigureAwait(false);
        var requested = ListTypes.UsesCastelletto(plan.ListType) ? plan.Totals.Exposure : 0m;
        var current = await castelletto.SnapshotAsync(bank, 0m, cancellationToken).ConfigureAwait(false);
        var after = await castelletto.SnapshotAsync(bank, requested, cancellationToken).ConfigureAwait(false);
        return new ListQuoteDto(
            plan.ListType,
            plan.Terms.PresentationDate,
            plan.ValueDate,
            plan.Currency,
            plan.Terms,
            plan.Totals,
            [
                .. plan.Rows.Select(r => mapper.Map<ListQuoteRowDto>(r.Effect) with
                {
                    ExposureAmount = r.Quote.Exposure,
                    BankDays = r.Quote.BankDays,
                    InterestAmount = r.Quote.Interest,
                    CommissionAmount = r.Quote.Commission,
                    NetAmount = r.Quote.Net,
                }),
            ],
            new CastellettoQuoteDto(after) { RequestedAmount = requested, Fits = requested <= current.AvailableAmount });
    }
}
