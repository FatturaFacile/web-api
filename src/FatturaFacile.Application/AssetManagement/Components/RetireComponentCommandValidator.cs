// <copyright file="RetireComponentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>Validates <see cref="RetireComponentCommand"/> (Laravel "RetireComponentRequest").</summary>
public sealed class RetireComponentCommandValidator : AbstractValidator<RetireComponentCommand>
{
    private static readonly string[] Statuses = ["replaced", "detached", "failed"];

    /// <summary>Initializes a new instance of the <see cref="RetireComponentCommandValidator"/> class.</summary>
    public RetireComponentCommandValidator()
    {
        this.Check((command, failures) => ContractRules.OneOf(failures, "status", command.Status, Presence.Optional, Statuses));
    }
}
