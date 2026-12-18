// <copyright file="DeleteRpProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="DeleteRpProfileCommand"/>.</summary>
/// <param name="profiles">The profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRpProfileCommandHandler(
    IRepository<RpEmployeeSkillProfile> profiles,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteRpProfileCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRpProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRpProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RpErrors.ProfileNotFound();
        profiles.Remove(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
