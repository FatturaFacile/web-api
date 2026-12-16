// <copyright file="CreatePaymentPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Validates <see cref="CreatePaymentPlanCommand"/>.</summary>
public sealed class CreatePaymentPlanCommandValidator : AbstractValidator<CreatePaymentPlanCommand>
{
    private const int MaxInstallments = 120;

    /// <summary>Initializes a new instance of the <see cref="CreatePaymentPlanCommandValidator"/> class.</summary>
    public CreatePaymentPlanCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
            ClmValidation.ExactLength(failures, "currency", command.Currency, Presence.Required, 3);
            ContractRules.Amount(failures, "total_amount", command.TotalAmount, Presence.Required, 0m, max: null, minExclusive: true);
            var start = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required) ? command.StartDate.Value : null;
            var end = ContractRules.Filled(failures, "end_date", command.EndDate, Presence.Required) ? command.EndDate.Value : null;
            ClmValidation.NotBefore(failures, "end_date", end, start, "start_date");
            ClmValidation.Uuids(failures, "receivable_item_ids", command.ReceivableItemIds);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
            CheckInstallments(failures, command.Installments);
        });
    }

    private static void CheckInstallments(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<PlanInstallmentFields>?> installments)
    {
        if (installments.Value is not { } list)
        {
            return;
        }

        if (list.Count > MaxInstallments)
        {
            ContractRules.Add(failures, "installments", "The installments field must not have more than 120 items.");
        }

        for (var index = 0; index < list.Count; index++)
        {
            var prefix = "installments." + index.ToString(CultureInfo.InvariantCulture) + ".";
            _ = ContractRules.Filled(failures, prefix + "due_date", list[index].DueDate, Presence.Required);
            ContractRules.Amount(failures, prefix + "amount", list[index].Amount, Presence.Required, 0m, max: null, minExclusive: true);
        }
    }
}
