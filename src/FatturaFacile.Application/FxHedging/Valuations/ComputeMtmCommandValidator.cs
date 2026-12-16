// <copyright file="ComputeMtmCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Valuations;

/// <summary>Validates <see cref="ComputeMtmCommand"/>: both fields are optional, the types are checked when the body is read.</summary>
public sealed class ComputeMtmCommandValidator : AbstractValidator<ComputeMtmCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ComputeMtmCommandValidator"/> class.</summary>
    public ComputeMtmCommandValidator()
    {
        this.Check((command, failures) => _ = ContractRules.Filled(failures, "valuation_date", command.ValuationDate, Presence.Optional));
    }
}
