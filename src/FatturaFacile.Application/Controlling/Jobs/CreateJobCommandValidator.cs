// <copyright file="CreateJobCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Validates <see cref="CreateJobCommand"/>.</summary>
public sealed class CreateJobCommandValidator : AbstractValidator<CreateJobCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateJobCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public CreateJobCommandValidator(ControllingLookups lookups)
    {
        this.Check((command, failures) => JobRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => JobRules.CheckLookupsAsync(failures, command, selfId: null, lookups, cancellationToken));
    }
}
