// <copyright file="CreateLeaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Validates <see cref="CreateLeaseCommand"/>.</summary>
public sealed class CreateLeaseCommandValidator : AbstractValidator<CreateLeaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateLeaseCommandValidator"/> class.</summary>
    /// <param name="lookups">The reference checks.</param>
    public CreateLeaseCommandValidator(LeaseLookups lookups)
    {
        this.Check((command, failures) => LeaseContractRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
