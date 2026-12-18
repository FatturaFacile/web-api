// <copyright file="GetPresenceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="GetPresenceQuery"/>.</summary>
public sealed class GetPresenceQueryValidator : AbstractValidator<GetPresenceQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPresenceQueryValidator"/> class.</summary>
    public GetPresenceQueryValidator()
    {
        this.Check<GetPresenceQuery>((query, failures) =>
        {
            if (query.State is { } state && !AttPresenceStates.All.Contains(state, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "state", "The selected state is invalid.");
            }
        });
    }
}
