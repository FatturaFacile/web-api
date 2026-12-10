// <copyright file="UpdateContractClauseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Validates <see cref="UpdateContractClauseCommand"/> (Laravel "SaveClauseRequest" on PUT): the fields that are sent are
/// required and, like in the legacy code, the code is not checked for uniqueness on a change.
/// </summary>
public sealed class UpdateContractClauseCommandValidator : AbstractValidator<UpdateContractClauseCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateContractClauseCommandValidator"/> class.
    /// </summary>
    public UpdateContractClauseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.RequiredWhenSent, ContractClause.CodeMaxLength);
            ContractRules.Text(failures, "title", command.Title, Presence.RequiredWhenSent, ContractClause.TitleMaxLength);
            ContractRules.Text(failures, "category", command.Category, Presence.Optional, ContractClause.CategoryMaxLength);
        });
    }
}
