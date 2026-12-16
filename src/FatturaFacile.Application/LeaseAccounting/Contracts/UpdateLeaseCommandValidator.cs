// <copyright file="UpdateLeaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Validates <see cref="UpdateLeaseCommand"/>.</summary>
public sealed class UpdateLeaseCommandValidator : AbstractValidator<UpdateLeaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateLeaseCommandValidator"/> class.</summary>
    /// <param name="lookups">The reference checks.</param>
    public UpdateLeaseCommandValidator(LeaseLookups lookups)
    {
        this.Check((command, failures) => LeaseContractRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
