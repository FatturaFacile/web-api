// <copyright file="RenderLetterPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="RenderLetterPdfQuery"/>.</summary>
/// <param name="previews">The previews.</param>
/// <param name="placeholders">The placeholders.</param>
/// <param name="clock">The clock.</param>
public sealed class RenderLetterPdfQueryHandler(CommunicationPreviews previews, CommunicationPlaceholders placeholders, TimeProvider clock)
    : IRequestHandler<RenderLetterPdfQuery, LetterPdf>
{
    /// <inheritdoc/>
    public Task<LetterPdf> Handle(RenderLetterPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LetterPdf> HandleCoreAsync(RenderLetterPdfQuery request, CancellationToken cancellationToken)
    {
        var preview = await previews.RenderAsync(request.Input, cancellationToken).ConfigureAwait(false);
        var company = await placeholders.CompanyNameAsync(cancellationToken).ConfigureAwait(false);
        _ = preview.Variables.TryGetValue("client_name", out var recipient);
        return LetterWriter.Write(company, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime), recipient, preview.Subject, preview.Body);
    }
}
