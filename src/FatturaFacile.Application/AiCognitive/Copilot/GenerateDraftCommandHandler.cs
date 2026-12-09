// <copyright file="GenerateDraftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Handles <see cref="GenerateDraftCommand"/>.
/// </summary>
/// <param name="drafts">The draft service.</param>
/// <param name="currentUser">The caller.</param>
public sealed class GenerateDraftCommandHandler(DraftGenerationService drafts, ICurrentUserService currentUser)
    : IRequestHandler<GenerateDraftCommand, DraftDto>
{
    /// <inheritdoc/>
    public Task<DraftDto> Handle(GenerateDraftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return drafts.DraftAsync(
            currentUser.UserId,
            request.Purpose.Value!,
            request.Language.Value!,
            request.Facts.Value!,
            request.Instructions.Or(fallback: null),
            cancellationToken);
    }
}
