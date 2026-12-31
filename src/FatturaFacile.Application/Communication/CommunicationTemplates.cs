// <copyright file="CommunicationTemplates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>The rules of the message templates.</summary>
/// <param name="templates">The templates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CommunicationTemplates(IRepository<CommunicationTemplate> templates, IMapper mapper)
{
    private const string FallbackLocale = "en";

    /// <summary>Gets a tracked template, if the tenant has it.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template, or null.</returns>
    public async Task<CommunicationTemplate?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } ? row : null;
    }

    /// <summary>Gets a tracked template.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    /// <exception cref="EntityNotFoundException">The template does not exist.</exception>
    public async Task<CommunicationTemplate> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await FindAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CommunicationErrors.TemplateNotFound();

    /// <summary>Copies the sent members to a template, refusing a second one of the same code, channel and language.</summary>
    /// <param name="template">The template.</param>
    /// <param name="input">The validated members.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">Another template has the same code, channel and language.</exception>
    public Task ApplyAsync(CommunicationTemplate template, TemplateInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(input);
        return ApplyCoreAsync(template, input, cancellationToken);
    }

    /// <summary>
    /// Finds the active template of a code and channel in the best language: the one asked for, then without region,
    /// then English.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="locale">The normalized language asked for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template, or null.</returns>
    public async Task<CommunicationTemplate?> ResolveAsync(string code, string channel, string? locale, CancellationToken cancellationToken)
    {
        string[] candidates = [.. new[] { locale, locale?.Split('-')[0], FallbackLocale }.OfType<string>().Distinct(StringComparer.Ordinal)];
        var found = await templates.ListAsync(t => t.Code == code && t.Channel == channel && t.IsActive && candidates.Contains(t.Locale), cancellationToken).ConfigureAwait(false);
        return candidates.Select(c => found.FirstOrDefault(t => string.Equals(t.Locale, c, StringComparison.Ordinal))).FirstOrDefault(t => t is not null);
    }

    /// <summary>Shows a template.</summary>
    /// <param name="template">The template.</param>
    /// <returns>The representation.</returns>
    public CommunicationTemplateDto Present(CommunicationTemplate template) => mapper.Map<CommunicationTemplateDto>(template);

    private async Task ApplyCoreAsync(CommunicationTemplate template, TemplateInput input, CancellationToken cancellationToken)
    {
        var (id, code, channel, locale) = (template.Id, input.Code!, input.Channel!, CommunicationRules.NormalizeLocale(input.Locale)!);
        if (await templates.AnyAsync(t => t.Id != id && t.Code == code && t.Channel == channel && t.Locale == locale, cancellationToken).ConfigureAwait(false))
        {
            throw CommunicationErrors.DuplicateTemplate();
        }

        template.Code = code;
        template.Channel = channel;
        template.Locale = locale;
        template.Subject = input.Subject;
        template.Body = input.Body!;
        template.IsActive = input.IsActive ?? template.IsActive;
    }
}
