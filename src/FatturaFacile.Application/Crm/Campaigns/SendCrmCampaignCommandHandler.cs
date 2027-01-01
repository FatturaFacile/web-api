// <copyright file="SendCrmCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Handles <see cref="SendCrmCampaignCommand"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="members">The members.</param>
/// <param name="audience">The audience.</param>
/// <param name="preferences">The consent and opt-out rules.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendCrmCampaignCommandHandler(
    IRepository<CrmCampaign> campaigns,
    IRepository<CrmCampaignMember> members,
    CrmCampaignAudience audience,
    ContactPreferences preferences,
    ICrmCampaignMailer mailer,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendCrmCampaignCommand, CrmCampaignSendDto>
{
    /// <inheritdoc/>
    public Task<CrmCampaignSendDto> Handle(SendCrmCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Reason(string? block, string? email) => block switch
    {
        SuppressionReasons.OptedOut or SuppressionReasons.ConsentWithdrawn => "opted_out",
        not null => "no_consent",
        _ => string.IsNullOrWhiteSpace(email) ? "no_email" : null,
    };

    private async Task<CrmCampaignSendDto> HandleCoreAsync(SendCrmCampaignCommand request, CancellationToken cancellationToken)
    {
        var campaign = await campaigns.GetByIdAsync(request.CampaignId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmCampaign), request.CampaignId);
        var id = campaign.Id;
        var all = await members.ListAsync(m => m.CampaignId == id, cancellationToken).ConfigureAwait(false);
        var pending = all.Where(m => m.SentAt is null).OrderBy(m => m.Id).ToList();
        var described = await audience.PresentAsync(pending, cancellationToken).ConfigureAwait(false);
        var subjects = pending.ConvertAll(m => m.ContactId ?? m.LeadId ?? Guid.Empty);
        var blocks = await preferences
            .BlockReasonsAsync(subjects, CommunicationChannelCodes.Email, CampaignPurposes.Marketing, cancellationToken)
            .ConfigureAwait(false);
        var reasons = new Dictionary<string, int>(StringComparer.Ordinal);
        var sent = 0;
        for (var index = 0; index < pending.Count; index++)
        {
            var member = pending[index];
            var email = described[index].Email;
            var reason = Reason(blocks.GetValueOrDefault(subjects[index]), email);
            if (reason is null)
            {
                await mailer.SendAsync(email!, request.Subject!, request.Body!, cancellationToken).ConfigureAwait(false);
                member.Status = CrmCampaignMemberStatuses.Sent;
                member.SentAt = clock.UtcNow;
                sent++;
            }
            else
            {
                member.Status = CrmCampaignMemberStatuses.Suppressed;
                reasons[reason] = reasons.GetValueOrDefault(reason) + 1;
            }

            member.SuppressionReason = reason;
            members.Update(member);

            // Saved one by one: a failure of the transport must not make a second run write to the same person again.
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(campaign.Status, CrmCampaignStatuses.Planned, StringComparison.Ordinal))
        {
            campaign.Status = CrmCampaignStatuses.Active;
            campaigns.Update(campaign);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new CrmCampaignSendDto(sent, reasons.Values.Sum(), all.Count - pending.Count, reasons);
    }
}
