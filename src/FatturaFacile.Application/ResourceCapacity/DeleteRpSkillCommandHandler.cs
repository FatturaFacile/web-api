// <copyright file="DeleteRpSkillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="DeleteRpSkillCommand"/>.</summary>
/// <param name="skills">The skills.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRpSkillCommandHandler(
    IRepository<RpSkill> skills,
    IRepository<RpEmployeeSkillProfile> profiles,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteRpSkillCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRpSkillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRpSkillCommand request, CancellationToken cancellationToken)
    {
        var skill = await skills.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RpErrors.SkillNotFound();
        foreach (var profile in await profiles.ListAsync(p => p.SkillId == request.Id, cancellationToken).ConfigureAwait(false))
        {
            profiles.Remove(profile);
        }

        skills.Remove(skill);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
