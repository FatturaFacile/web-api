// <copyright file="CommunicationPreviews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Communication;

/// <summary>Renders previews: sample or document values, overridden by the sent ones.</summary>
/// <param name="templates">The template rules.</param>
/// <param name="placeholders">The placeholders.</param>
public sealed class CommunicationPreviews(CommunicationTemplates templates, CommunicationPlaceholders placeholders)
{
    /// <summary>Renders a preview; a placeholder without a value stays as written.</summary>
    /// <param name="input">The preview.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered preview.</returns>
    /// <exception cref="FieldRuleViolationException">The template does not exist.</exception>
    public Task<TemplatePreviewDto> RenderAsync(TemplatePreviewInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return RenderCoreAsync(input, cancellationToken);
    }

    private async Task<TemplatePreviewDto> RenderCoreAsync(TemplatePreviewInput input, CancellationToken cancellationToken)
    {
        var (subject, body) = (input.Subject, input.Body);
        if (input.TemplateId is { } id)
        {
            var template = await templates.FindAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CommunicationErrors.UnknownTemplate();
            subject ??= template.Subject;
            body ??= template.Body;
        }

        var sample = input.DocumentId is null;
        var values = sample
            ? CommunicationPlaceholders.Samples()
            : await placeholders.ForDocumentAsync(input.DocumentType!, input.DocumentId!.Value, cancellationToken).ConfigureAwait(false);
        foreach (var (name, value) in CommunicationText.Values(input.Variables))
        {
            values[name] = value;
        }

        var names = CommunicationText.Placeholders(subject, body);
        return new TemplatePreviewDto(
            subject is null ? null : CommunicationText.Fill(subject, values, singleLine: true),
            CommunicationText.Fill(body ?? string.Empty, values, singleLine: false),
            names,
            [.. names.Where(n => !values.ContainsKey(n))],
            sample,
            values.AsReadOnly());
    }
}
