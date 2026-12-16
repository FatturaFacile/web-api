// <copyright file="CreateExclusionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Validates <see cref="CreateExclusionCommand"/>.</summary>
public sealed class CreateExclusionCommandValidator : AbstractValidator<CreateExclusionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateExclusionCommandValidator"/> class.</summary>
    public CreateExclusionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
            ContractRules.OneOf(failures, "type", command.Type, Presence.Required, DebtCollectionLookups.ExclusionTypes);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 500);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }
}
