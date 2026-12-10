// <copyright file="SendDailySummaryNowCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Handles <see cref="SendDailySummaryNowCommand"/>: another member can only be targeted by an owner or administrator and must
/// belong to the company, and a recipient on the suppression list is refused.
/// </summary>
/// <param name="access">The report access.</param>
/// <param name="directory">The account directory.</param>
/// <param name="blacklist">The suppression list.</param>
/// <param name="queue">The report queue.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendDailySummaryNowCommandHandler(
    ReportAccess access,
    IMfaDirectory directory,
    IRepository<EmailBlacklistEntry> blacklist,
    ReportQueue queue,
    IUnitOfWork unitOfWork) : IRequestHandler<SendDailySummaryNowCommand, ReportQueuedDto>
{
    /// <inheritdoc/>
    public Task<ReportQueuedDto> Handle(SendDailySummaryNowCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReportQueuedDto> HandleCoreAsync(SendDailySummaryNowCommand command, CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var actorId = access.RequireUser();
        var targetId = command.UserId ?? actorId;
        if (targetId != actorId)
        {
            if (!await access.IsAdministratorAsync(actorId, cancellationToken).ConfigureAwait(false))
            {
                throw ReportErrors.AdministratorRequired();
            }

            if (!await access.IsMemberAsync(targetId, cancellationToken).ConfigureAwait(false))
            {
                throw ReportErrors.TargetUserNotMember();
            }
        }

        var account = (await directory.ListAsync([targetId], cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? throw ReportErrors.TargetUserNotMember();
        var email = account.Email.Trim().ToLowerInvariant();
        if (await blacklist.AnyAsync(e => e.Email == email, cancellationToken).ConfigureAwait(false))
        {
            throw ReportErrors.RecipientBlacklisted();
        }

        await queue.QueueAsync(tenantId, targetId, account.Email, isTest: false, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ReportQueuedDto(Queued: true, account.Email, IsTest: false);
    }
}
