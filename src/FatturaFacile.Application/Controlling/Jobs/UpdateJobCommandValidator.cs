// <copyright file="UpdateJobCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Validates <see cref="UpdateJobCommand"/>.</summary>
public sealed class UpdateJobCommandValidator : AbstractValidator<UpdateJobCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateJobCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public UpdateJobCommandValidator(ControllingLookups lookups)
    {
        this.Check((command, failures) => JobRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => JobRules.CheckLookupsAsync(failures, command, command.Id, lookups, cancellationToken));
    }
}
