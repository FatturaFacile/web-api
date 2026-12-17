// <copyright file="CompleteEightDActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="CompleteEightDActionCommand"/>.</summary>
public sealed class CompleteEightDActionCommandValidator : AbstractValidator<CompleteEightDActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteEightDActionCommandValidator"/> class.</summary>
    public CompleteEightDActionCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "evidence_notes", command.EvidenceNotes, Presence.Optional, 5000));
    }
}
