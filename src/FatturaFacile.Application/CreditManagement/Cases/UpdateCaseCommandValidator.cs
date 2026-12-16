// <copyright file="UpdateCaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Validates <see cref="UpdateCaseCommand"/> (Laravel "CollectionCaseUpdateRequest").</summary>
public sealed class UpdateCaseCommandValidator : AbstractValidator<UpdateCaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCaseCommandValidator"/> class.</summary>
    public UpdateCaseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "priority", command.Priority, Presence.Optional, CreditCasePriorities.All);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }
}
