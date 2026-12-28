// <copyright file="PreviewTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="PreviewTemplateQuery"/>.</summary>
/// <param name="previews">The previews.</param>
public sealed class PreviewTemplateQueryHandler(CommunicationPreviews previews) : IRequestHandler<PreviewTemplateQuery, TemplatePreviewDto>
{
    /// <inheritdoc/>
    public Task<TemplatePreviewDto> Handle(PreviewTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return previews.RenderAsync(request.Input, cancellationToken);
    }
}
