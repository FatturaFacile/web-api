// <copyright file="UpdateRpSkillCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="UpdateRpSkillCommand"/>.</summary>
public sealed class UpdateRpSkillCommandValidator : AbstractValidator<UpdateRpSkillCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRpSkillCommandValidator"/> class.</summary>
    /// <param name="skills">The skills.</param>
    public UpdateRpSkillCommandValidator(IRepository<RpSkill> skills)
    {
        this.Check<UpdateRpSkillCommand>((command, failures) => RpSkillValidation.Check(failures, command));
        this.CheckLookups<UpdateRpSkillCommand>((command, failures, cancellationToken) => RpSkillValidation.UniqueAsync(skills, failures, command, command.Id, cancellationToken));
    }
}
