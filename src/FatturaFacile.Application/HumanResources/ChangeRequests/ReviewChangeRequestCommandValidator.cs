// <copyright file="ReviewChangeRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Validates <see cref="ReviewChangeRequestCommand"/>.</summary>
public sealed class ReviewChangeRequestCommandValidator : AbstractValidator<ReviewChangeRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReviewChangeRequestCommandValidator"/> class.</summary>
    public ReviewChangeRequestCommandValidator()
    {
        this.Check<ReviewChangeRequestCommand>((command, failures) =>
        {
            if (command.Status.Or(fallback: null) is not (ProfileChangeStatuses.Approved or ProfileChangeStatuses.Rejected))
            {
                ContractRules.Add(failures, "status", "The status field must be approved or rejected.");
            }

            ContractRules.Text(failures, "rejection_reason", command.RejectionReason, Presence.Optional, 500);
        });
    }
}
