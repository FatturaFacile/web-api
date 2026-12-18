// <copyright file="ListCorrectionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="ListCorrectionsQuery"/>.</summary>
public sealed class ListCorrectionsQueryValidator : AbstractValidator<ListCorrectionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCorrectionsQueryValidator"/> class.</summary>
    public ListCorrectionsQueryValidator()
    {
        this.Check<ListCorrectionsQuery>((query, failures) =>
        {
            if (query.Status is { } status && !AttCorrectionStatuses.All.Contains(status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }
        });
    }
}
