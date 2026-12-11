// <copyright file="SaveQcRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Validates <see cref="SaveQcRuleCommand"/> (Laravel "SaveQcRuleRequest").
/// </summary>
public sealed class SaveQcRuleCommandValidator : AbstractValidator<SaveQcRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveQcRuleCommandValidator"/> class.
    /// </summary>
    public SaveQcRuleCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, SaveQcRuleCommand command)
    {
        ContractRules.OneOf(failures, "scope_type", command.ScopeType, Presence.Required, QcScopes.All);
        _ = ContractRules.Filled(failures, "scope_id", command.ScopeId, Presence.Required);
        _ = ContractRules.Filled(failures, "is_required", command.IsRequired, Presence.Required);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, GoodsReceivingQcRule.NotesMaxLength);
    }
}
