// <copyright file="DismissPurchaseSuggestionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Handles <see cref="DismissPurchaseSuggestionCommand"/> (Laravel "PurchaseSuggestionService::dismiss"): only an open suggestion
/// can be dismissed (422 on the "status" key otherwise).
/// </summary>
/// <param name="suggestions">The purchase suggestions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DismissPurchaseSuggestionCommandHandler(IRepository<PurchaseSuggestion> suggestions, IUnitOfWork unitOfWork)
    : IRequestHandler<DismissPurchaseSuggestionCommand, PurchaseSuggestionDto>
{
    /// <inheritdoc/>
    public Task<PurchaseSuggestionDto> Handle(DismissPurchaseSuggestionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseSuggestionDto> HandleCoreAsync(DismissPurchaseSuggestionCommand request, CancellationToken cancellationToken)
    {
        var suggestion = await suggestions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ProcurementErrors.PurchaseSuggestionMissing();
        if (!suggestion.IsOpen)
        {
            throw ProcurementErrors.RuleViolation("status", "Only an open suggestion can be dismissed.");
        }

        suggestion.Dismiss();
        suggestions.Update(suggestion);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PurchaseSuggestionPresenter.Map(suggestion);
    }
}
