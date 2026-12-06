// <copyright file="ConvertPurchaseSuggestionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Handles <see cref="ConvertPurchaseSuggestionsCommand"/> (Laravel "PurchaseSuggestionService::convert"): every suggestion must
/// exist, be open and have a supplier offer (422 on the "suggestion_ids" key otherwise).
/// </summary>
/// <param name="suggestions">The purchase suggestions.</param>
/// <param name="converter">The converter that writes the orders.</param>
/// <param name="loader">The loader that presents the orders.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConvertPurchaseSuggestionsCommandHandler(
    IRepository<PurchaseSuggestion> suggestions,
    PurchaseSuggestionConverter converter,
    PurchaseOrderLoader loader,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConvertPurchaseSuggestionsCommand, IReadOnlyList<PurchaseOrderDto>>
{
    private const string Field = "suggestion_ids";

    /// <inheritdoc/>
    public Task<IReadOnlyList<PurchaseOrderDto>> Handle(ConvertPurchaseSuggestionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseOrderDto>> HandleCoreAsync(ConvertPurchaseSuggestionsCommand request, CancellationToken cancellationToken)
    {
        var ids = request.SuggestionIds!.Distinct().ToList();
        var found = await suggestions.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        if (found.Count != ids.Count)
        {
            throw ProcurementErrors.RuleViolation(Field, "A suggestion does not exist in the active company.");
        }

        if (found.Any(s => !s.IsOpen || s.SupplierId is null))
        {
            throw ProcurementErrors.RuleViolation(Field, "Only open suggestions with a supplier offer can be ordered.");
        }

        var byId = found.ToDictionary(s => s.Id);
        var requested = ids.ConvertAll(id => byId[id]);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var orders = await converter.ConvertAsync(requested, today, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.PresentManyAsync(orders.ToList(), cancellationToken).ConfigureAwait(false);
    }
}
