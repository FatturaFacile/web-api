// <copyright file="RejectCorrectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="RejectCorrectionCommand"/>.</summary>
public sealed class RejectCorrectionCommandValidator : AbstractValidator<RejectCorrectionCommand>
{
    private const int MinLength = 3;

    /// <summary>Initializes a new instance of the <see cref="RejectCorrectionCommandValidator"/> class.</summary>
    public RejectCorrectionCommandValidator()
    {
        this.Check<RejectCorrectionCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "rejection_reason", command.RejectionReason, Presence.Required, 1000);
            if (command.RejectionReason.Or(fallback: null)?.Trim() is { Length: > 0 and < MinLength })
            {
                ContractRules.Add(failures, "rejection_reason", "The rejection reason field must be at least 3 characters.");
            }
        });
    }
}
