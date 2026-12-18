// <copyright file="CreateRpProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="CreateRpProfileCommand"/>.</summary>
/// <param name="profiles">The profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="views">The views.</param>
public sealed class CreateRpProfileCommandHandler(
    IRepository<RpEmployeeSkillProfile> profiles,
    IUnitOfWork unitOfWork,
    RpProfileViews views) : IRequestHandler<CreateRpProfileCommand, RpProfileDto>
{
    /// <inheritdoc/>
    public Task<RpProfileDto> Handle(CreateRpProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpProfileDto> HandleCoreAsync(CreateRpProfileCommand request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId.Or(fallback: null)!.Value;
        var skillId = request.SkillId.Or(fallback: null)!.Value;
        var existing = await profiles.ListAsync(p => p.EmployeeId == employeeId && p.SkillId == skillId, cancellationToken).ConfigureAwait(false);
        var profile = existing.Count > 0 ? existing[0] : new RpEmployeeSkillProfile { EmployeeId = employeeId, SkillId = skillId };
        profile.ProficiencyLevel = request.ProficiencyLevel.Or(fallback: null)!.Value;
        profile.ValidUntilDate = request.ValidUntilDate.Or(fallback: null);
        if (existing.Count > 0)
        {
            profiles.Update(profile);
        }
        else
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.BuildAsync([profile], cancellationToken).ConfigureAwait(false))[0];
    }
}
