// <copyright file="AgentCommissionsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AgentCommissions.Common;

/// <summary>
/// The problems of the agent commissions.
/// </summary>
public static class AgentCommissionsErrors
{
    /// <summary>The agent profile does not exist.</summary>
    public const string AgentNotFound = "agent_commissions_agent_not_found";

    /// <summary>The zone does not exist.</summary>
    public const string ZoneNotFound = "agent_commissions_zone_not_found";

    /// <summary>The commission rule does not exist.</summary>
    public const string RuleNotFound = "agent_commissions_rule_not_found";

    /// <summary>The fiscal parameter override does not exist.</summary>
    public const string FiscalParameterNotFound = "agent_commissions_fiscal_parameter_not_found";

    /// <summary>The ledger entry does not exist.</summary>
    public const string EntryNotFound = "agent_commissions_entry_not_found";

    /// <summary>The sales representative of a profile does not exist.</summary>
    public const string RepresentativeInvalid = "agent_commissions_representative_invalid";

    /// <summary>The sales representative already has a profile.</summary>
    public const string RepresentativeTaken = "agent_commissions_representative_taken";

    /// <summary>The parent profile does not exist.</summary>
    public const string ParentInvalid = "agent_commissions_parent_invalid";

    /// <summary>The agent profile of a rule does not exist.</summary>
    public const string RuleAgentInvalid = "agent_commissions_rule_agent_invalid";

    /// <summary>The product category of a rule does not exist.</summary>
    public const string CategoryInvalid = "agent_commissions_category_invalid";

    /// <summary>The customer of a rule does not exist.</summary>
    public const string CustomerInvalid = "agent_commissions_customer_invalid";

    /// <summary>The zone of a rule does not exist.</summary>
    public const string ZoneInvalid = "agent_commissions_zone_invalid";

    /// <summary>The code of a zone is already used.</summary>
    public const string ZoneCodeTaken = "agent_commissions_zone_code_taken";

    /// <summary>The parent agent is not valid for the agent.</summary>
    public const string InvalidParent = "invalid_parent";

    /// <summary>The tiers do not start at zero or are not contiguous.</summary>
    public const string InvalidTiers = "invalid_tiers";

    /// <summary>The rule has neither a percentage nor a fixed amount.</summary>
    public const string RateRequired = "rate_required";

    /// <summary>Gets the problem of an unknown agent profile.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Agent() => new(AgentNotFound, "Agent profile not found.", parameters: null);

    /// <summary>Gets the problem of an unknown zone.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Zone() => new(ZoneNotFound, "Zone not found.", parameters: null);

    /// <summary>Gets the problem of an unknown rule.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Rule() => new(RuleNotFound, "Commission rule not found.", parameters: null);

    /// <summary>Gets the problem of an unknown fiscal parameter override.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException FiscalParameter() => new(FiscalParameterNotFound, "Fiscal parameter not found.", parameters: null);

    /// <summary>Gets the problem of an unknown ledger entry.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Entry() => new(EntryNotFound, "Ledger entry not found.", parameters: null);

    /// <summary>Gets the problem of a reference to a record that does not exist.</summary>
    /// <param name="code">The code of the problem.</param>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Selection(string code, string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return new FieldRuleViolationException(code, field, $"The selected {field.Replace('_', ' ')} is invalid.");
    }

    /// <summary>Gets the problem of a sales representative that already has a profile.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RepresentativeAlreadyProfiled() =>
        new(RepresentativeTaken, "sales_representative_id", "The sales representative id has already been taken.");

    /// <summary>Gets the problem of a zone code that is already used.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ZoneCode() => new(ZoneCodeTaken, "code", "The code has already been taken.");

    /// <summary>Gets the refusal of an invalid parent agent.</summary>
    /// <param name="message">The reason.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException ParentRefused(string message) => new(InvalidParent, message);

    /// <summary>Gets the refusal of an invalid tier table.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException TiersRefused() => new(InvalidTiers, "Invalid tiers.");

    /// <summary>Gets the refusal of a rule without a rate.</summary>
    /// <param name="message">The reason.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException RateMissing(string message) => new(RateRequired, message);
}
