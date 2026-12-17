// <copyright file="TransitionCmmsWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Cmms;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="TransitionCmmsWorkOrderCommand"/>.</summary>
public sealed class TransitionCmmsWorkOrderCommandValidator : AbstractValidator<TransitionCmmsWorkOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionCmmsWorkOrderCommandValidator"/> class.</summary>
    public TransitionCmmsWorkOrderCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "to", command.To, Presence.Required, CmmsWorkOrderVocabulary.Statuses);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, CmmsWorkOrderRules.TextLimit);
            ContractRules.Text(failures, "root_cause", command.RootCause, Presence.Optional, CmmsWorkOrderRules.TextLimit);
            ContractRules.Text(failures, "resolution_notes", command.ResolutionNotes, Presence.Optional, CmmsWorkOrderRules.TextLimit);
            ContractRules.Text(failures, "failure_mode", command.FailureMode, Presence.Optional, CmmsWorkOrderRules.FailureModeLimit);
        });
    }
}
