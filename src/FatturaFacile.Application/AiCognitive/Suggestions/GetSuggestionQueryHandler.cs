// <copyright file="GetSuggestionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Handles <see cref="GetSuggestionQuery"/>.
/// </summary>
/// <param name="suggestions">The suggestions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetSuggestionQueryHandler(IRepository<CognitiveSuggestion> suggestions, IMapper mapper)
    : IRequestHandler<GetSuggestionQuery, SuggestionDto>
{
    /// <inheritdoc/>
    public Task<SuggestionDto> Handle(GetSuggestionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SuggestionDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var suggestion = await suggestions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AiCognitiveErrors.Suggestion(id);
        return mapper.Map<SuggestionDto>(suggestion);
    }
}
