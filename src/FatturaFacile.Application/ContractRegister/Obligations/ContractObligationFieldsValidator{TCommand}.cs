// <copyright file="ContractObligationFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ContractRegister;
using FluentValidation;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// The rules of the obligation form (Laravel "SaveContractObligationRequest"): the kind, the title and the due day are required, an
/// amount and a currency go together.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
public abstract class ContractObligationFieldsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : ContractObligationFields
{
    private const int AmountDecimals = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractObligationFieldsValidator{TCommand}"/> class.
    /// </summary>
    protected ContractObligationFieldsValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "title", command.Title, Presence.Required, ContractObligation.TitleMaxLength);
            ContractRules.OneOf(failures, "type", command.Type, Presence.Required, ContractObligationTypes.All);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, ContractObligation.DescriptionMaxLength);
            ContractRules.OneOf(failures, "responsible_party", command.ResponsibleParty, Presence.Optional, ContractObligationTypes.Parties);
            _ = ContractRules.Filled(failures, "due_date", command.DueDate, Presence.Required);
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Optional, min: 0m, max: null);
            if (command.Amount.Value is { } amount && decimal.Round(amount, AmountDecimals, MidpointRounding.ToEven) != amount)
            {
                ContractRules.Add(failures, "amount", "The amount field must have 0 to 2 decimal places.");
            }

            if (command.Currency.Value is { Length: not ContractObligation.CurrencyLength and > 0 })
            {
                ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
            }

            if (command.Amount.Value is not null && string.IsNullOrEmpty(command.Currency.Value))
            {
                ContractRules.Add(failures, "currency", "The currency field is required when amount is present.");
            }

            if (!string.IsNullOrEmpty(command.Currency.Value) && command.Amount.Value is null)
            {
                ContractRules.Add(failures, "amount", "The amount field is required when currency is present.");
            }

            ContractRules.WholeNumber(failures, "remind_days_before", command.RemindDaysBefore, Presence.Optional, 0);
            if (command.RemindDaysBefore.Value is { } days && days > ContractObligation.MaxRemindDaysBefore)
            {
                ContractRules.Add(failures, "remind_days_before", $"The remind days before field must not be greater than {ContractObligation.MaxRemindDaysBefore}.");
            }
        });
    }
}
