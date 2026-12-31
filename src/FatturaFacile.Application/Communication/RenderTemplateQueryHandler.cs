// <copyright file="RenderTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="RenderTemplateQuery"/>.</summary>
/// <param name="templates">The template rules.</param>
public sealed class RenderTemplateQueryHandler(CommunicationTemplates templates) : IRequestHandler<RenderTemplateQuery, RenderedTemplateDto>
{
    /// <inheritdoc/>
    public Task<RenderedTemplateDto> Handle(RenderTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RenderedTemplateDto> HandleCoreAsync(RenderTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var values = CommunicationText.Values(request.Variables);
        var missing = CommunicationText.Placeholders(template.Subject, template.Body).Where(n => !values.ContainsKey(n)).ToList();
        if (missing.Count > 0)
        {
            throw CommunicationErrors.MissingVariables(missing);
        }

        var subject = template.Subject is null ? null : CommunicationText.Fill(template.Subject, values, singleLine: true);
        return new RenderedTemplateDto(subject, CommunicationText.Fill(template.Body, values, singleLine: false));
    }
}
