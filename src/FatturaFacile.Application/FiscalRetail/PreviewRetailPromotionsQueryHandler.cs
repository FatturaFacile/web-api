// <copyright file="PreviewRetailPromotionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="PreviewRetailPromotionsQuery"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="pricer">The pricer.</param>
public sealed class PreviewRetailPromotionsQueryHandler(IRepository<PosTerminal> terminals, RetailTicketPricer pricer)
    : IRequestHandler<PreviewRetailPromotionsQuery, RetailTicketPreviewDto>
{
    /// <inheritdoc/>
    public Task<RetailTicketPreviewDto> Handle(PreviewRetailPromotionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailTicketPreviewDto> HandleCoreAsync(PreviewRetailPromotionsQuery request, CancellationToken cancellationToken)
    {
        PosTerminal? terminal = null;
        if (request.PosTerminalId is { } id)
        {
            terminal = await terminals.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw new FieldRuleViolationException("pos_reference_not_found", "pos_terminal_id", "The selected record does not exist.");
        }

        return await pricer.QuoteAsync(request.Items!, terminal?.PriceListId, cancellationToken).ConfigureAwait(false);
    }
}
