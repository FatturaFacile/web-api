// <copyright file="CreateRpSkillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="CreateRpSkillCommand"/>.</summary>
/// <param name="skills">The skills.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateRpSkillCommandHandler(
    IRepository<RpSkill> skills,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateRpSkillCommand, RpSkillDto>
{
    /// <inheritdoc/>
    public Task<RpSkillDto> Handle(CreateRpSkillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpSkillDto> HandleCoreAsync(CreateRpSkillCommand request, CancellationToken cancellationToken)
    {
        var skill = new RpSkill();
        RpSkillChanges.Apply(skill, request);
        await skills.AddAsync(skill, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RpSkillDto>(skill);
    }
}
