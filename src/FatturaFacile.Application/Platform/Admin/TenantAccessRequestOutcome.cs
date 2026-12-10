// <copyright file="TenantAccessRequestOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The last steps of a decision on a <see cref="TenantAccessRequest"/>: audit, save, notify the requester and describe
/// the decided request.
/// </summary>
/// <param name="requests">The access request repository.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TenantAccessRequestOutcome(
    IRepository<TenantAccessRequest> requests,
    ISecurityAuditWriter audit,
    IAuthMailer mailer,
    TenantAccessRequestAssembler assembler,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Audits and saves the decision, notifies the requester and describes the request.
    /// </summary>
    /// <param name="request">The decided request.</param>
    /// <param name="account">The requester.</param>
    /// <param name="auditEvent">The audit event of the decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The described request.</returns>
    public Task<TenantAccessRequestDto> CompleteAsync(TenantAccessRequest request, AdminAccount account, string auditEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(account);
        return CompleteCoreAsync(request, account, auditEvent, cancellationToken);
    }

    private async Task<TenantAccessRequestDto> CompleteCoreAsync(TenantAccessRequest request, AdminAccount account, string auditEvent, CancellationToken cancellationToken)
    {
        requests.Update(request);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = auditEvent, SubjectUserId = request.UserId, TenantId = request.TenantId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var kind = request.TenantId is null ? AuthMailKind.AccessRejected : AuthMailKind.AccessApproved;
        await mailer.SendAsync(new AuthMail(kind, account.Email, account.Name, account.Locale, string.Empty, clock.UtcNow), cancellationToken).ConfigureAwait(false);
        return (await assembler.AssembleAsync([request], cancellationToken).ConfigureAwait(false))[0];
    }
}
