// <copyright file="CloseEightDReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="CloseEightDReportCommand"/>.</summary>
public sealed class CloseEightDReportCommandValidator : AbstractValidator<CloseEightDReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseEightDReportCommandValidator"/> class.</summary>
    public CloseEightDReportCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "recognition_notes", command.RecognitionNotes, Presence.Optional, 10000);
            ContractRules.Text(failures, "closure_notes", command.ClosureNotes, Presence.Optional, 5000);
        });
    }
}
