// <copyright file="AgentFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AgentCommissions;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// The rules shared by the commands that write agent profiles.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class AgentFieldsValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : AgentFields
{
    private const decimal PercentMax = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="AgentFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the type and the regime must be present.</param>
    protected AgentFieldsValidator(bool isCreate)
    {
        RequiredChoice(c => c.AgentType, "agent_type", AgentTypes.All, _ => isCreate);
        RequiredChoice(c => c.FiscalRegime, "fiscal_regime", FiscalRegimes.All, _ => isCreate);
        Choice(c => c.EnasarcoMandate, "enasarco_mandate", EnasarcoMandates.All);
        RequiredChoice(c => c.AccrualBasis, "accrual_basis", AccrualBases.All, _ => false);
        RequiredChoice(c => c.SettlementChannel, "settlement_channel", SettlementChannels.All, _ => false);
        Choice(c => c.ParentSplitMode, "parent_split_mode", SplitModes.All);
        Text(c => c.EnasarcoRegistrationNumber, "enasarco_registration_number", AgentProfile.RegistrationNumberMaxLength);
        Text(c => c.TaxCode, "tax_code", AgentProfile.FiscalCodeMaxLength);
        Text(c => c.VatNumber, "vat_number", AgentProfile.FiscalCodeMaxLength);
        Text(c => c.Notes, "notes", AgentProfile.NotesMaxLength);
        Percent(c => c.ParentSplitValue, "parent_split_value");
        Percent(c => c.DefaultRate, "default_rate");
        Flag(c => c.HasOwnOrganization, "has_own_organization");
        Flag(c => c.VatApplies, "vat_applies");
        Flag(c => c.FirrEnabled, "firr_enabled");
        Flag(c => c.IsActive, "is_active");
        RequiredWithParent(c => c.ParentSplitMode.Value is null, "parent_split_mode");
        RequiredWithParent(c => c.ParentSplitValue.Value is null, "parent_split_value");
        _ = RuleFor(c => c.ContractEnd.Value)
            .Must((command, end) => end is null || command.ContractStart.Value is not { } start || end.Value >= start)
            .WithMessage("The contract end field must be a date after or equal to contract start.")
            .OverridePropertyName("contract_end");
    }

    private void Percent(Func<TCommand, Optional<decimal?>> get, string field)
    {
        _ = RuleFor(c => get(c).Value)
            .Must(value => value is null or (>= 0m and <= PercentMax))
            .WithMessage($"The {Label(field)} field must be between 0 and 100.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }

    private void Flag(Func<TCommand, Optional<bool?>> get, string field)
    {
        _ = RuleFor(c => get(c).Value)
            .NotNull()
            .WithMessage($"The {Label(field)} field must be true or false.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }

    private void RequiredWithParent(Func<TCommand, bool> isMissing, string field)
    {
        _ = RuleFor(c => c)
            .Must(c => !isMissing(c))
            .WithMessage($"The {Label(field)} field is required when parent agent profile id is present.")
            .When(c => c.ParentAgentProfileId.Value is not null)
            .OverridePropertyName(field);
    }
}
