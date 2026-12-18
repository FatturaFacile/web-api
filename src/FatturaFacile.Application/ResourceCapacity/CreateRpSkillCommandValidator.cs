// <copyright file="CreateRpSkillCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="CreateRpSkillCommand"/>.</summary>
public sealed class CreateRpSkillCommandValidator : AbstractValidator<CreateRpSkillCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRpSkillCommandValidator"/> class.</summary>
    /// <param name="skills">The skills.</param>
    public CreateRpSkillCommandValidator(IRepository<RpSkill> skills)
    {
        this.Check<CreateRpSkillCommand>((command, failures) => RpSkillValidation.Check(failures, command));
        this.CheckLookups<CreateRpSkillCommand>((command, failures, cancellationToken) => RpSkillValidation.UniqueAsync(skills, failures, command, Guid.Empty, cancellationToken));
    }
}
