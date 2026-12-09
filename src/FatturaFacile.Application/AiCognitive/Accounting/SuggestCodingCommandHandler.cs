// <copyright file="SuggestCodingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Suggestions;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Handles <see cref="SuggestCodingCommand"/>.
/// </summary>
/// <param name="coding">The coding service.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SuggestCodingCommandHandler(CodingService coding, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<SuggestCodingCommand, SuggestionDto>
{
    /// <inheritdoc/>
    public Task<SuggestionDto> Handle(SuggestCodingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SuggestionDto> HandleCoreAsync(SuggestCodingCommand command, CancellationToken cancellationToken)
    {
        var transaction = new CodingRequest(
            command.Description.Value!,
            command.Amount.Or(fallback: null),
            command.Counterparty.Or(fallback: null),
            command.SourceType.Value!,
            command.SourceReference.Or(fallback: null));
        var suggestion = await coding.SuggestAsync(currentUser.UserId, transaction, cancellationToken).ConfigureAwait(false);
        return mapper.Map<SuggestionDto>(suggestion);
    }
}
