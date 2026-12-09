// <copyright file="ApproveSuggestionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Handles <see cref="ApproveSuggestionCommand"/> (Laravel "ApproveAiSuggestionHandler"). The approval runs in the transaction of the
/// request, so a record that was created is rolled back with the decision when the execution fails.
/// </summary>
/// <param name="service">The review queue.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ApproveSuggestionCommandHandler(SuggestionService service, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<ApproveSuggestionCommand, SuggestionDto>
{
    /// <inheritdoc/>
    public Task<SuggestionDto> Handle(ApproveSuggestionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SuggestionDto> HandleCoreAsync(ApproveSuggestionCommand command, CancellationToken cancellationToken)
    {
        var edited = command.EditedPayload.Value is { } element ? AiJson.ToObject(element) : null;
        var suggestion = await service
            .ApproveAsync(command.Id, currentUser.UserId, edited, command.Feedback.Or(fallback: null), cancellationToken)
            .ConfigureAwait(false);
        return mapper.Map<SuggestionDto>(suggestion);
    }
}
