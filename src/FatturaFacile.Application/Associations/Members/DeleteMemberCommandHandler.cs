// <copyright file="DeleteMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="DeleteMemberCommand"/>.</summary>
/// <remarks>A soft delete.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMemberCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMemberCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteMemberCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        members.Remove(member);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
