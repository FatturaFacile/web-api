// <copyright file="ResolveScanConflictCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>Validates <see cref="ResolveScanConflictCommand"/>.</summary>
public sealed class ResolveScanConflictCommandValidator : AbstractValidator<ResolveScanConflictCommand>
{
    /// <summary>Apply the event again.</summary>
    public const string Retry = "retry";

    /// <summary>It was handled by hand.</summary>
    public const string Accept = "accept";

    /// <summary>Drop it.</summary>
    public const string Discard = "discard";

    /// <summary>Initializes a new instance of the <see cref="ResolveScanConflictCommandValidator"/> class.</summary>
    public ResolveScanConflictCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Action is not (Retry or Accept or Discard))
            {
                ContractRules.Add(failures, "action", "The selected action is invalid.");
            }

            if (command.Note is { Length: > 500 })
            {
                ContractRules.Add(failures, "note", "The note field must not be greater than 500 characters.");
            }
        });
    }
}
