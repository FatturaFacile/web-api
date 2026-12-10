// <copyright file="ClmObligationFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Clm;
using FluentValidation;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// The rules of the obligation forms (Laravel "SaveClmObligationRequest"): the title, the kind and the due day are required
/// on creation and "sometimes required" on a change.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
public abstract class ClmObligationFieldsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : ClmObligationFields
{
    private const int DescriptionMaxLength = 3000;
    private const int RecurrenceMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClmObligationFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the form creates an obligation (otherwise it changes one).</param>
    protected ClmObligationFieldsValidator(bool isCreate)
    {
        var needed = isCreate ? Presence.Required : Presence.RequiredWhenSent;
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "title", command.Title, needed, ClmContractObligation.TitleMaxLength);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, DescriptionMaxLength);
            ContractRules.OneOf(failures, "obligation_type", command.ObligationType, needed, ClmObligationTypes.All);
            _ = ContractRules.Filled(failures, "due_date", command.DueDate, needed);
            ContractRules.Text(failures, "recurrence_rule", command.RecurrenceRule, Presence.Optional, RecurrenceMaxLength);
            if (command.RecurrenceRule.Value is { } rule && !string.IsNullOrWhiteSpace(rule) && rule.Length <= RecurrenceMaxLength && ClmRecurrenceRule.Parse(rule) is null)
            {
                ContractRules.Add(failures, "recurrence_rule", "The recurrence rule field format is invalid.");
            }

            ContractRules.OneOf(failures, "status", command.Status, Presence.RequiredWhenSent, ClmObligationStatuses.All);
        });
    }
}
