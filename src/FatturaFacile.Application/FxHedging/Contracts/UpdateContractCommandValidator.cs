// <copyright file="UpdateContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Validates <see cref="UpdateContractCommand"/>: a field that is sent must be filled.</summary>
public sealed class UpdateContractCommandValidator : AbstractValidator<UpdateContractCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateContractCommandValidator"/> class.</summary>
    public UpdateContractCommandValidator()
    {
        this.Check((command, failures) => FxContractRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
