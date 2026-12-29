// <copyright file="GetDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="GetDashboardQuery"/>.
/// </summary>
/// <param name="deadlines">The deadlines.</param>
/// <param name="messages">The messages.</param>
/// <param name="accounts">The mailboxes.</param>
/// <param name="service">The deadline service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetDashboardQueryHandler(
    IRepository<LegalDeadline> deadlines,
    IRepository<CertifiedMessage> messages,
    IRepository<CertifiedMailAccount> accounts,
    DeadlineService service,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    /// <inheritdoc/>
    public Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await service.RefreshAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var urgency = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var level in UrgencyLevels.All)
        {
            urgency[level] = await deadlines.CountAsync(
                d => d.Status == CertifiedMailVocabulary.DeadlineOpen && d.UrgencyLevel == level,
                cancellationToken).ConfigureAwait(false);
        }

        var open = CertifiedMailVocabulary.OpenTriage.ToList();
        var escalated = await messages.CountAsync(
            m => m.Direction == CertifiedMailVocabulary.Inbound && m.EscalationLevel > 0 && m.AcknowledgedAt == null && open.Contains(m.TriageStatus),
            cancellationToken).ConfigureAwait(false);
        var unassigned = await messages.CountAsync(
            m => m.Direction == CertifiedMailVocabulary.Inbound && m.TriageStatus == CertifiedMailVocabulary.Unassigned,
            cancellationToken).ConfigureAwait(false);
        var unacknowledged = await messages.CountAsync(
            m => m.Direction == CertifiedMailVocabulary.Inbound && m.AcknowledgedAt == null && open.Contains(m.TriageStatus),
            cancellationToken).ConfigureAwait(false);
        var unverified = await messages.CountAsync(
            m => m.Direction == CertifiedMailVocabulary.Inbound && m.SignatureStatus != CertifiedMailVocabulary.SignatureValid,
            cancellationToken).ConfigureAwait(false);
        var pending = await messages.CountAsync(m => m.PreservationState == CertifiedMailVocabulary.PreservationPending, cancellationToken).ConfigureAwait(false);
        var mailboxes = (await accounts.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .Select(a => new DashboardAccountDto(a.Id, a.Name, a.ProviderType, a.ConnectionStatus, a.LastSyncAt))
            .ToList();
        return new DashboardDto(urgency, escalated, unassigned, unacknowledged, unverified, pending, urgency[UrgencyLevels.ExpiredBlack], mailboxes);
    }
}
