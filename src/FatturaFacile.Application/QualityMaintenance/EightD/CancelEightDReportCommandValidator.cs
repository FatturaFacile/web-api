// <copyright file="CancelEightDReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="CancelEightDReportCommand"/>.</summary>
public sealed class CancelEightDReportCommandValidator : AbstractValidator<CancelEightDReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelEightDReportCommandValidator"/> class.</summary>
    public CancelEightDReportCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 2000));
    }
}
