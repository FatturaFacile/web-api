// <copyright file="CompleteWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Validates <see cref="CompleteWorkOrderCommand"/> (Laravel "RefurbishedWorkOrderRequest").
/// </summary>
public sealed class CompleteWorkOrderCommandValidator : AbstractValidator<CompleteWorkOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteWorkOrderCommandValidator"/> class.
    /// </summary>
    public CompleteWorkOrderCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.OneOf(failures, "work_order_status", command.WorkOrderStatus, Presence.Optional, RefurbishedWorkOrderStatuses.All);
            ContractRules.Amount(failures, "refurbishment_cost", command.RefurbishmentCost, Presence.Optional, 0m, RefurbishedItem.MaxAmount);
            ContractRules.Amount(failures, "suggested_sale_price", command.SuggestedSalePrice, Presence.Optional, 0m, RefurbishedItem.MaxAmount);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, RefurbishedItem.NotesMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
