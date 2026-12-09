// <copyright file="AgentCommissionsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AgentCommissions.Agents;
using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Application.AgentCommissions.Ledger;
using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.AgentCommissions.Zones;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.AgentCommissions;

/// <summary>
/// Reads the JSON bodies of the agent commissions, reporting values of the wrong type with the validation errors.
/// </summary>
public static class AgentCommissionsPayload
{
    /// <summary>Reads a new agent profile.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateAgentCommand> CreateAgentAsync(JsonElement body, IValidator<CreateAgentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithAgentFields(reader, body, new CreateAgentCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an agent profile.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateAgentCommand> UpdateAgentAsync(Guid id, JsonElement body, IValidator<UpdateAgentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithAgentFields(reader, body, new UpdateAgentCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new zone.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateZoneCommand> CreateZoneAsync(JsonElement body, IValidator<CreateZoneCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithZoneFields(reader, body, new CreateZoneCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a zone.</summary>
    /// <param name="id">The zone.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateZoneCommand> UpdateZoneAsync(Guid id, JsonElement body, IValidator<UpdateZoneCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithZoneFields(reader, body, new UpdateZoneCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new commission rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRuleCommand> CreateRuleAsync(JsonElement body, IValidator<CreateRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithRuleFields(reader, body, new CreateRuleCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a commission rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRuleCommand> UpdateRuleAsync(Guid id, JsonElement body, IValidator<UpdateRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithRuleFields(reader, body, new UpdateRuleCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the period of a ledger synchronisation.</summary>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SyncCommissionsCommand> SyncAsync(JsonElement body, IValidator<SyncCommissionsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SyncCommissionsCommand
        {
            From = reader.ReadDateOnly(body, "from"),
            To = reader.ReadDateOnly(body, "to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the override of a fiscal parameter.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveFiscalParameterCommand> SaveFiscalParameterAsync(JsonElement body, IValidator<SaveFiscalParameterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveFiscalParameterCommand
        {
            Code = reader.ReadString(body, "code"),
            MandateType = reader.ReadString(body, "mandate_type"),
            Year = reader.ReadInt(body, "year"),
            Value = reader.ReadDecimal(body, "value"),
            Payload = reader.ReadStructure(body, "payload"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the agent and the period of a statement to draw up.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateStatementCommand> GenerateStatementAsync(JsonElement body, IValidator<GenerateStatementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithPeriodFields(reader, body, new GenerateStatementCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the agent and the period of a statement to preview.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewStatementQuery> PreviewStatementAsync(JsonElement body, IValidator<PreviewStatementQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = WithPeriodFields(reader, body, new PreviewStatementQuery());
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the date of the commission invoice of a statement.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PrepareSelfBillingCommand> PrepareSelfBillingAsync(Guid id, JsonElement body, IValidator<PrepareSelfBillingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PrepareSelfBillingCommand { Id = id, Date = reader.ReadDateOnly(body, "date") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the payment of a statement.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PayStatementCommand> PayStatementAsync(Guid id, JsonElement body, IValidator<PayStatementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PayStatementCommand
        {
            Id = id,
            Reference = reader.ReadString(body, "reference"),
            PaidOn = reader.ReadDateOnly(body, "paid_on"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the dispatch of a statement to its agent.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SendStatementCommand> SendStatementAsync(Guid id, JsonElement body, IValidator<SendStatementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SendStatementCommand
        {
            Id = id,
            Recipient = reader.ReadString(body, "recipient"),
            Locale = reader.ReadString(body, "locale"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(string list, int index, string field) => $"{list}.{index.ToString(CultureInfo.InvariantCulture)}.{field}";

    private static T WithPeriodFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : StatementPeriodFields =>
        (T)((StatementPeriodFields)command with
        {
            AgentProfileId = reader.ReadGuid(body, "agent_profile_id"),
            PeriodStart = reader.ReadDateOnly(body, "period_start"),
            PeriodEnd = reader.ReadDateOnly(body, "period_end"),
            PeriodType = reader.ReadString(body, "period_type"),
        });

    private static T WithAgentFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : AgentFields =>
        (T)((AgentFields)command with
        {
            SalesRepresentativeId = reader.ReadGuid(body, "sales_representative_id"),
            AgentType = reader.ReadString(body, "agent_type"),
            FiscalRegime = reader.ReadString(body, "fiscal_regime"),
            EnasarcoMandate = reader.ReadString(body, "enasarco_mandate"),
            ParentAgentProfileId = reader.ReadGuid(body, "parent_agent_profile_id"),
            ParentSplitMode = reader.ReadString(body, "parent_split_mode"),
            ParentSplitValue = reader.ReadDecimal(body, "parent_split_value"),
            AccrualBasis = reader.ReadString(body, "accrual_basis"),
            DefaultRate = reader.ReadDecimal(body, "default_rate"),
            SettlementChannel = reader.ReadString(body, "settlement_channel"),
            HasOwnOrganization = reader.ReadBoolean(body, "has_own_organization"),
            VatApplies = reader.ReadBoolean(body, "vat_applies"),
            FirrEnabled = reader.ReadBoolean(body, "firr_enabled"),
            EnasarcoRegistrationNumber = reader.ReadString(body, "enasarco_registration_number"),
            TaxCode = reader.ReadString(body, "tax_code"),
            VatNumber = reader.ReadString(body, "vat_number"),
            ContractStart = reader.ReadDateOnly(body, "contract_start"),
            ContractEnd = reader.ReadDateOnly(body, "contract_end"),
            Notes = reader.ReadString(body, "notes"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        });

    private static T WithZoneFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : ZoneFields =>
        (T)((ZoneFields)command with
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Country = reader.ReadString(body, "country"),
            Regions = reader.ReadStringList(body, "regions"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        });

    private static T WithRuleFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : RuleFields =>
        (T)((RuleFields)command with
        {
            AgentProfileId = reader.ReadGuid(body, "agent_profile_id"),
            Name = reader.ReadString(body, "name"),
            ProductCategoryId = reader.ReadGuid(body, "product_category_id"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ZoneId = reader.ReadGuid(body, "zone_id"),
            RateType = reader.ReadString(body, "rate_type"),
            Rate = reader.ReadDecimal(body, "rate"),
            FixedAmount = reader.ReadDecimal(body, "fixed_amount"),
            AccrualBasis = reader.ReadString(body, "accrual_basis"),
            Priority = reader.ReadInt(body, "priority"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Tiers = Tiers(reader, body),
        });

    private static Optional<IReadOnlyList<CommissionTierInput>?> Tiers(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "tiers");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<CommissionTierInput>? tiers = raw.Value?
            .Select((item, index) => new CommissionTierInput(
                reader.ReadDecimal(item, "threshold_from", Path("tiers", index, "threshold_from")).Value,
                reader.ReadDecimal(item, "threshold_to", Path("tiers", index, "threshold_to")).Value,
                reader.ReadDecimal(item, "rate", Path("tiers", index, "rate")).Value))
            .ToList();
        return new Optional<IReadOnlyList<CommissionTierInput>?>(tiers);
    }
}
