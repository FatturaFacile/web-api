// <copyright file="ReissueQrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>Handles <see cref="ReissueQrCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="credentials">The credential service.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReissueQrCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMembership> memberships,
    AssociationCredentialService credentials,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReissueQrCommand, IssuedQrDto>
{
    /// <inheritdoc/>
    public Task<IssuedQrDto> Handle(ReissueQrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IssuedQrDto> HandleCoreAsync(ReissueQrCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var held = await memberships.ListAsync(m => m.MemberId == member.Id && m.Status == AssociationMembership.ActiveStatus, cancellationToken).ConfigureAwait(false);
        var current = held.Where(m => m.IsCurrentOn(today)).OrderByDescending(m => m.ValidTo).FirstOrDefault();
        var expiresAt = current?.ValidTo.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
        var credential = await credentials.IssueQrAsync(member.Id, expiresAt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new IssuedQrDto(credential.Id, credential.ExpiresAt);
    }
}
