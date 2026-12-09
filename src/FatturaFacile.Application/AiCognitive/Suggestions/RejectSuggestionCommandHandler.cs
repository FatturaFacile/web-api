// <copyright file="RejectSuggestionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Handles <see cref="RejectSuggestionCommand"/> (Laravel "RejectAiSuggestionHandler").
/// </summary>
/// <param name="service">The review queue.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RejectSuggestionCommandHandler(SuggestionService service, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<RejectSuggestionCommand, SuggestionDto>
{
    /// <inheritdoc/>
    public Task<SuggestionDto> Handle(RejectSuggestionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SuggestionDto> HandleCoreAsync(RejectSuggestionCommand command, CancellationToken cancellationToken)
    {
        var suggestion = await service.RejectAsync(command.Id, currentUser.UserId, command.Reason.Value!, cancellationToken).ConfigureAwait(false);
        return mapper.Map<SuggestionDto>(suggestion);
    }
}
