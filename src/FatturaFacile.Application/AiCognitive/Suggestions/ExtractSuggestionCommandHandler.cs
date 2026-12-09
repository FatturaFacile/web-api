// <copyright file="ExtractSuggestionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Handles <see cref="ExtractSuggestionCommand"/> (Laravel "ExecuteCognitivePipelineHandler").
/// </summary>
/// <param name="pipeline">The extraction pipeline.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ExtractSuggestionCommandHandler(CognitivePipelineService pipeline, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<ExtractSuggestionCommand, SuggestionDto>
{
    /// <inheritdoc/>
    public Task<SuggestionDto> Handle(ExtractSuggestionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SuggestionDto> HandleCoreAsync(ExtractSuggestionCommand command, CancellationToken cancellationToken)
    {
        var suggestion = await pipeline
            .RunAsync(currentUser.UserId, command.Kind.Value!, command.SourceType.Value!, command.Text.Value!, command.SourceReference.Or(fallback: null), cancellationToken)
            .ConfigureAwait(false);
        return mapper.Map<SuggestionDto>(suggestion);
    }
}
