// <copyright file="CalculateLetterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Handles <see cref="CalculateLetterQuery"/>.</summary>
/// <param name="texts">The translated labels.</param>
public sealed class CalculateLetterQueryHandler(ToolTexts texts) : IRequestHandler<CalculateLetterQuery, LetterDto>
{
    /// <inheritdoc/>
    public Task<LetterDto> Handle(CalculateLetterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<LetterDto> HandleCoreAsync(LetterInput input, CancellationToken cancellationToken)
    {
        var labels = await LetterLabels.LoadAsync(texts, input.Language, cancellationToken).ConfigureAwait(false);
        return LetterBuilder.Build(input, labels.Title).Letter;
    }
}
