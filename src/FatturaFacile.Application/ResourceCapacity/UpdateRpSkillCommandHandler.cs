// <copyright file="UpdateRpSkillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="UpdateRpSkillCommand"/>.</summary>
/// <param name="skills">The skills.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateRpSkillCommandHandler(
    IRepository<RpSkill> skills,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateRpSkillCommand, RpSkillDto>
{
    /// <inheritdoc/>
    public Task<RpSkillDto> Handle(UpdateRpSkillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpSkillDto> HandleCoreAsync(UpdateRpSkillCommand request, CancellationToken cancellationToken)
    {
        var skill = await skills.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RpErrors.SkillNotFound();
        RpSkillChanges.Apply(skill, request);
        skills.Update(skill);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RpSkillDto>(skill);
    }
}
