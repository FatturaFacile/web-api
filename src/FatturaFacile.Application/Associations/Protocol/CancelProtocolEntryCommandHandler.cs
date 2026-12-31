// <copyright file="CancelProtocolEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Handles <see cref="CancelProtocolEntryCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="entries">The protocol entries.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class CancelProtocolEntryCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProtocolEntry> entries,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CancelProtocolEntryCommand, ProtocolEntryDto>
{
    /// <inheritdoc/>
    public Task<ProtocolEntryDto> Handle(CancelProtocolEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProtocolEntryDto> HandleCoreAsync(CancelProtocolEntryCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var entry = await entries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Protocol entry not found.");
        if (entry.CancelledAt is not null)
        {
            throw AssociationErrors.Conflict("association_governance.protocol_already_cancelled", "This protocol entry is already cancelled.");
        }

        entry.CancelledAt = timeProvider.GetUtcNow().UtcDateTime;
        entry.CancellationReason = request.Reason;
        entries.Update(entry);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ProtocolEntryMapping.ToDto(entry, protector);
    }
}
