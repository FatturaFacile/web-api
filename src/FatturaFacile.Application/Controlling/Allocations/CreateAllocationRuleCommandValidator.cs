// <copyright file="CreateAllocationRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Validates <see cref="CreateAllocationRuleCommand"/>.</summary>
public sealed class CreateAllocationRuleCommandValidator : AbstractValidator<CreateAllocationRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateAllocationRuleCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public CreateAllocationRuleCommandValidator(ControllingLookups lookups)
    {
        this.Check((command, failures) => AllocationRuleRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => AllocationRuleRules.CheckLookupsAsync(failures, command, lookups, cancellationToken));
    }
}
