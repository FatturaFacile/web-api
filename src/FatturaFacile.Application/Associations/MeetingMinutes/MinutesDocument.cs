// <copyright file="MinutesDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>The minutes as a PDF.</summary>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="protector">The field protection.</param>
/// <param name="texts">The localized texts.</param>
public sealed class MinutesDocument(IRepository<Tenant> tenants, ITenantProvider tenantProvider, ISecretProtector protector, MeetingTexts texts)
{
    /// <summary>Renders the minutes.</summary>
    /// <param name="minutes">The minutes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<ReadOnlyMemory<byte>> RenderAsync(AssociationMinutes minutes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(minutes);
        return RenderCoreAsync(minutes, cancellationToken);
    }

    private async Task<ReadOnlyMemory<byte>> RenderCoreAsync(AssociationMinutes minutes, CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var company = string.IsNullOrWhiteSpace(tenant?.LegalName) ? tenant?.Name ?? string.Empty : tenant.LegalName;
        var heading = minutes.Number is null ? minutes.Title : $"{minutes.Title} - {minutes.Number}";
        var body = protector.Unprotect(minutes.BodyProtected).ReplaceLineEndings("\n").Split('\n');
        string footer;
        if (minutes.ApprovedAt is { } approvedAt)
        {
            var date = approvedAt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            footer = await texts.TextAsync("minutes_approved_on", $"Approved on {date}", cancellationToken, ("date", date)).ConfigureAwait(false) + " - " + minutes.ContentHash;
        }
        else
        {
            footer = await texts.TextAsync("minutes_draft", "Draft", cancellationToken).ConfigureAwait(false);
        }

        List<string> lines = [.. MeetingLetters.Wrap(heading), string.Empty, .. body.SelectMany(MeetingLetters.Wrap), string.Empty, .. MeetingLetters.Wrap(footer)];
        return SimplePdfWriter.Write(company, lines);
    }
}
