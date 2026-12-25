// <copyright file="RecipientViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Builds the responses of the recipients and their declarations.</summary>
/// <param name="certificates">The declarations.</param>
/// <param name="notifications">The INL communications.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RecipientViews(
    IRepository<AgentReducedWithholdingCertificate> certificates,
    IRepository<OccasionalInlNotification> notifications,
    IDateTimeProvider clock,
    IMapper mapper)
{
    /// <summary>The days before the end of validity from which a declaration is expiring.</summary>
    public const int ExpiringDays = 60;

    /// <summary>Maps a declaration with its status of today.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The response.</returns>
    public RecipientCertificateDto Certificate(AgentReducedWithholdingCertificate declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        return mapper.Map<RecipientCertificateDto>(declaration) with { Status = Status(declaration, DateOnly.FromDateTime(clock.UtcNow)) };
    }

    /// <summary>Gets the declarations of a recipient, latest end of validity first.</summary>
    /// <param name="recipientId">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The declarations.</returns>
    public async Task<IReadOnlyList<RecipientCertificateDto>> CertificatesAsync(Guid recipientId, CancellationToken cancellationToken)
    {
        var rows = await certificates.ListAsync(c => c.RecipientProfileId == recipientId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(c => c.ValidTo).ThenBy(c => c.Id).Select(Certificate)];
    }

    /// <summary>Gets a recipient with its declarations and INL communications.</summary>
    /// <param name="profile">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public Task<RecipientDto> DetailAsync(RecipientProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return DetailCoreAsync(profile, cancellationToken);
    }

    private static string Status(AgentReducedWithholdingCertificate declaration, DateOnly today)
    {
        return declaration switch
        {
            _ when declaration.ValidTo < today => "expired",
            _ when declaration.ValidFrom > today => "upcoming",
            _ when declaration.ValidTo <= today.AddDays(ExpiringDays) => "expiring",
            _ => "active",
        };
    }

    private async Task<RecipientDto> DetailCoreAsync(RecipientProfile profile, CancellationToken cancellationToken)
    {
        var id = profile.Id;
        var sent = await notifications.ListAsync(n => n.RecipientProfileId == id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RecipientDto>(profile) with
        {
            Certificates = await CertificatesAsync(id, cancellationToken).ConfigureAwait(false),
            InlNotifications = [.. sent.OrderByDescending(n => n.WorkStartDate).ThenBy(n => n.Id).Select(mapper.Map<RecipientInlNotificationDto>)],
        };
    }
}
