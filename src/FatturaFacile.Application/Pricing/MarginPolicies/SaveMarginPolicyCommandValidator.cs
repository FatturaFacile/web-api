// <copyright file="SaveMarginPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Pricing;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Validates <see cref="SaveMarginPolicyCommand"/> (Laravel "MarginPolicyRequest": a PUT validates the scope and the margin only
/// when it sends them; the scoped record is required unless the sent scope is GLOBAL).
/// </summary>
public sealed class SaveMarginPolicyCommandValidator : AbstractValidator<SaveMarginPolicyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveMarginPolicyCommandValidator"/> class.
    /// </summary>
    public SaveMarginPolicyCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            var presence = command.Id is null ? Presence.Required : Presence.RequiredWhenSent;
            ContractRules.OneOf(failures, "scope", command.Scope, presence, MarginScopes.All);
            ContractRules.Amount(failures, "min_margin_percent", command.MinMarginPercent, presence, MarginPolicy.MinPercent, MarginPolicy.MaxPercent);
            if (!string.Equals(command.Scope.Value, MarginScopes.Global, StringComparison.Ordinal) && command.ScopeId.Value is null)
            {
                ContractRules.Add(failures, "scope_id", "The scope id field is required unless scope is in GLOBAL.");
            }

            ContractRules.OneOf(failures, "cost_basis", command.CostBasis, Presence.Optional, MarginCostBases.All);
            ContractRules.Text(failures, "requires_approval_role", command.RequiresApprovalRole, Presence.Optional, MarginPolicy.RoleMaxLength);
            if (command.BlockOnViolation.HasValue && command.BlockOnViolation.Value is null)
            {
                ContractRules.Add(failures, "block_on_violation", "The block on violation field must be true or false.");
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
