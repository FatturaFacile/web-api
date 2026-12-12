// <copyright file="HandOffReplenishmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Handles <see cref="HandOffReplenishmentCommand"/> (the legacy "PurchaseSuggestionService::handOff"): the procurement generator creates
/// the suggestions that are missing for the reorder rules and the demand of the tenant; the new ones are answered.
/// </summary>
/// <param name="generator">The purchase suggestion generator of the procurement module.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class HandOffReplenishmentCommandHandler(PurchaseSuggestionGenerator generator, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<HandOffReplenishmentCommand, ReplenishmentHandOffDto>
{
    /// <inheritdoc/>
    public Task<ReplenishmentHandOffDto> Handle(HandOffReplenishmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ReplenishmentHandOffDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var created = await generator.GenerateAsync(today, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var data = created.Select(PurchaseSuggestionPresenter.Map)
            .Select(s => new ReplenishmentHandOffItemDto(s.Id, s.Source, s.SourceId, s.Quantity, s.SupplierId, s.Status))
            .ToList();
        return new ReplenishmentHandOffDto(data.Count, data);
    }
}
