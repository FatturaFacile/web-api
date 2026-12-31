// <copyright file="AssignMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="AssignMessageCommand"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenant">The active company.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignMessageCommandHandler(
    IRepository<CertifiedMessage> messages,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenant,
    CertifiedMailViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignMessageCommand, MessageDetailDto>
{
    /// <inheritdoc/>
    public Task<MessageDetailDto> Handle(AssignMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MessageDetailDto> HandleCoreAsync(AssignMessageCommand request, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        var tenantId = tenant.TenantId;
        if (request.UserId is { } user
            && !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == user && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false))
        {
            throw CertifiedMailErrors.AssigneeNotMember();
        }

        var role = string.IsNullOrWhiteSpace(request.Role) ? null : request.Role.Trim();
        message.AssignedUserId = request.UserId;
        message.AssignedRole = role;
        if (CertifiedMailVocabulary.OpenTriage.Contains(message.TriageStatus, StringComparer.Ordinal)
            && !string.Equals(message.TriageStatus, CertifiedMailVocabulary.InProgress, StringComparison.Ordinal))
        {
            message.TriageStatus = CertifiedMailVocabulary.Assigned;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(message.Id, cancellationToken).ConfigureAwait(false);
    }
}
