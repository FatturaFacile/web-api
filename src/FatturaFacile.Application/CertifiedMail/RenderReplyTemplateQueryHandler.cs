// <copyright file="RenderReplyTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="RenderReplyTemplateQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="messages">The messages.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenant">The active company.</param>
/// <param name="clock">The clock.</param>
public sealed partial class RenderReplyTemplateQueryHandler(
    IRepository<CertifiedReplyTemplate> templates,
    IRepository<CertifiedMessage> messages,
    IRepository<Tenant> companies,
    ITenantProvider tenant,
    IDateTimeProvider clock)
    : IRequestHandler<RenderReplyTemplateQuery, RenderedTemplateDto>
{
    [GeneratedRegex("\\{\\{\\s*(?<name>[a-z_]+)\\s*\\}\\}", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Placeholder { get; }

    /// <inheritdoc/>
    public Task<RenderedTemplateDto> Handle(RenderReplyTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Interpolate(string text, Dictionary<string, string> values) =>
        Placeholder.Replace(text, match => values.GetValueOrDefault(match.Groups["name"].Value, string.Empty));

    private async Task<RenderedTemplateDto> HandleCoreAsync(RenderReplyTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.TemplateNotFound();
        var message = await messages.GetByIdAsync(request.MessageId!.Value, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        var company = tenant.TenantId is { } id ? await companies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;

        // The number and date formats follow the language of the template.
        var culture = CultureInfo.GetCultureInfo(template.Locale switch { "de" => "de-CH", "fr" => "fr-CH", "en" => "en-GB", _ => "it-IT" });
        var amount = message.Amount is { } value ? $"{message.Currency} {value.ToString("N2", culture)}".Trim() : string.Empty;
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["case_number"] = message.CaseReference ?? string.Empty,
            ["protocol"] = message.PecMessageId ?? message.MessageId,
            ["entity_name"] = message.IssuingAuthority ?? message.FromAddress ?? string.Empty,
            ["authority"] = message.IssuingAuthority ?? string.Empty,
            ["date"] = clock.UtcNow.ToString("d", culture),
            ["amount"] = amount,
            ["company_name"] = company?.LegalName ?? string.Empty,
        };
        return new RenderedTemplateDto(Interpolate(template.SubjectTemplate, values), Interpolate(template.BodyTemplate, values), values);
    }
}
