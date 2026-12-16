// <copyright file="ReverseImpairmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Validates <see cref="ReverseImpairmentCommand"/> (Laravel "ReverseImpairmentRequest").</summary>
public sealed class ReverseImpairmentCommandValidator : AbstractValidator<ReverseImpairmentCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int ReasonLimit = 2000;

    /// <summary>Initializes a new instance of the <see cref="ReverseImpairmentCommandValidator"/> class.</summary>
    public ReverseImpairmentCommandValidator()
    {
        this.Check((command, failures) =>
        {
            AssetRules.RequiredDecimalPlaces(failures, "recoverable_amount", command.RecoverableAmount, 2, 0m, MaxMoney);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonLimit);
        });
    }
}
