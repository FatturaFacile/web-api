// <copyright file="RecordComplaintRootCauseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Validates <see cref="RecordComplaintRootCauseCommand"/>.</summary>
public sealed class RecordComplaintRootCauseCommandValidator : AbstractValidator<RecordComplaintRootCauseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordComplaintRootCauseCommandValidator"/> class.</summary>
    public RecordComplaintRootCauseCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "root_cause", command.RootCause, Presence.Required, 4000));
    }
}
