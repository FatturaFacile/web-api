// <copyright file="SubmitChangeRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Validates <see cref="SubmitChangeRequestCommand"/>.</summary>
public sealed class SubmitChangeRequestCommandValidator : AbstractValidator<SubmitChangeRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitChangeRequestCommandValidator"/> class.</summary>
    public SubmitChangeRequestCommandValidator()
    {
        this.Check<SubmitChangeRequestCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "field_group", command.FieldGroup, Presence.Optional, 48);
            if (command.ProposedPayload.Or(fallback: null) is { Count: > 0 } payload)
            {
                _ = ProfilePayload.Read(payload, failures);
            }
            else
            {
                ContractRules.Add(failures, "proposed_payload", "The proposed payload field is required.");
            }
        });
    }
}
