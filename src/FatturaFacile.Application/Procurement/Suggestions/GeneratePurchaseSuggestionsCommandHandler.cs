// <copyright file="GeneratePurchaseSuggestionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Handles <see cref="GeneratePurchaseSuggestionsCommand"/> (Laravel "PurchaseSuggestionService::generate").
/// </summary>
/// <param name="generator">The generator.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GeneratePurchaseSuggestionsCommandHandler(PurchaseSuggestionGenerator generator, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<GeneratePurchaseSuggestionsCommand, IReadOnlyList<PurchaseSuggestionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PurchaseSuggestionDto>> Handle(GeneratePurchaseSuggestionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseSuggestionDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var created = await generator.GenerateAsync(today, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. created.Select(PurchaseSuggestionPresenter.Map)];
    }
}
