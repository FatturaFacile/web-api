// <copyright file="ReverseEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Validates <see cref="ReverseEntryCommand"/> (Laravel "RunRequest" without a preview).</summary>
public sealed class ReverseEntryCommandValidator : AbstractValidator<ReverseEntryCommand>
{
    private const int MaxReason = 255;

    /// <summary>Initializes a new instance of the <see cref="ReverseEntryCommandValidator"/> class.</summary>
    public ReverseEntryCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, MaxReason));
    }
}
