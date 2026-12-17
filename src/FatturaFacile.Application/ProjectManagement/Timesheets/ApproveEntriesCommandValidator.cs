// <copyright file="ApproveEntriesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="ApproveEntriesCommand"/>.</summary>
public sealed class ApproveEntriesCommandValidator : AbstractValidator<ApproveEntriesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApproveEntriesCommandValidator"/> class.</summary>
    public ApproveEntriesCommandValidator()
    {
        this.Check((command, failures) => TimesheetRules.Selection(failures, "entry_ids", command.EntryIds, 500));
    }
}
