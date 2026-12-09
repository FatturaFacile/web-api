// <copyright file="SuggestReconciliationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Suggestions;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Handles <see cref="SuggestReconciliationCommand"/>.
/// </summary>
/// <param name="reconciliation">The reconciliation service.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SuggestReconciliationCommandHandler(ReconciliationService reconciliation, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<SuggestReconciliationCommand, IReadOnlyList<SuggestionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SuggestionDto>> Handle(SuggestReconciliationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SuggestionDto>> HandleCoreAsync(SuggestReconciliationCommand command, CancellationToken cancellationToken)
    {
        var found = await reconciliation
            .SuggestAsync(currentUser.UserId, command.Limit.Or(fallback: null) ?? ReconciliationService.DefaultLimit, cancellationToken)
            .ConfigureAwait(false);
        return [.. found.Select(mapper.Map<SuggestionDto>)];
    }
}
