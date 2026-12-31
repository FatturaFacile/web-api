// <copyright file="RemoveGuardianshipCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Handles <see cref="RemoveGuardianshipCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="guardianships">The guardianships.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveGuardianshipCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationGuardianship> guardianships,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveGuardianshipCommand>
{
    /// <inheritdoc/>
    public Task Handle(RemoveGuardianshipCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RemoveGuardianshipCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var guardianship = await guardianships.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Guardian not found.");
        guardianships.Remove(guardianship);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
