// <copyright file="PreviewOmniTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="PreviewOmniTemplateQuery"/>.</summary>
/// <param name="rules">The template rules.</param>
public sealed class PreviewOmniTemplateQueryHandler(OmniTemplates rules)
    : IRequestHandler<PreviewOmniTemplateQuery, OmniTemplatePreviewDto>
{
    /// <inheritdoc/>
    public Task<OmniTemplatePreviewDto> Handle(PreviewOmniTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniTemplatePreviewDto> HandleCoreAsync(PreviewOmniTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = request.TemplateId is { } id ? await rules.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var body = template?.BodyText ?? request.BodyText!;
        var buttons = request.InteractiveButtons ?? OmniTemplateText.Read<OmniButton>(template?.ButtonsJson);
        var shown = buttons.Select(b => new OmniButton(b.Id ?? string.Empty, b.Type ?? "quick_reply", b.Label ?? string.Empty, b.Url)).ToList();
        return new OmniTemplatePreviewDto(OmniTemplateText.Render(body, request.Variables), shown);
    }
}
