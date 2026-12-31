// <copyright file="ListPresetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="ListPresetsQuery"/>.
/// </summary>
public sealed class ListPresetsQueryHandler : IRequestHandler<ListPresetsQuery, IReadOnlyList<PresetDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PresetDto>> Handle(ListPresetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        IReadOnlyList<PresetDto> presets = MailboxPresets.All
            .Select(p => new PresetDto(
                p.Code,
                p.Code,
                p.ProviderType,
                CertifiedMailVocabulary.JurisdictionOf(p.ProviderType),
                p.ImapHost,
                MailboxPresets.ImapPort,
                p.SmtpHost,
                MailboxPresets.SmtpPort))
            .ToList();
        return Task.FromResult(presets);
    }
}
