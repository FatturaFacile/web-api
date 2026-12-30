// <copyright file="IntercompanyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Intercompany;
using FluentValidation;

namespace FatturaFacile.Api.Intercompany;

/// <summary>
/// Reads the request bodies and filters of the intercompany routes.
/// </summary>
public static class IntercompanyPayload
{
    /// <summary>Reads the settings.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateIntercompanySettingsCommand> SettingsAsync(Guid groupId, JsonElement body, IValidator<UpdateIntercompanySettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateIntercompanySettingsCommand(groupId)
        {
            MirrorMode = reader.ReadString(body, "mirror_mode").Value,
            AutoMirror = reader.ReadBoolean(body, "auto_mirror").Value,
            SyncPayments = reader.ReadBoolean(body, "sync_payments").Value,
            NettingEnabled = reader.ReadBoolean(body, "netting_enabled").Value,
            AmountTolerance = reader.ReadDecimal(body, "amount_tolerance").Value,
            DateToleranceDays = reader.ReadInt(body, "date_tolerance_days").Value,
            DefaultStandard = reader.ReadString(body, "default_standard").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a party link.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateIntercompanyPartyLinkCommand> PartyLinkAsync(Guid groupId, JsonElement body, IValidator<CreateIntercompanyPartyLinkCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateIntercompanyPartyLinkCommand(groupId)
        {
            EntityTenantId = reader.ReadGuid(body, "entity_tenant_id").Value,
            CounterpartyTenantId = reader.ReadGuid(body, "counterparty_tenant_id").Value,
            ContactId = reader.ReadGuid(body, "contact_id").Value,
            Role = reader.ReadString(body, "role").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a period rate.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveIntercompanyPeriodRateCommand> PeriodRateAsync(Guid groupId, JsonElement body, IValidator<SaveIntercompanyPeriodRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveIntercompanyPeriodRateCommand(groupId)
        {
            Currency = reader.ReadString(body, "currency").Value,
            RateType = reader.ReadString(body, "rate_type").Value,
            PeriodEnd = reader.ReadDateOnly(body, "period_end").Value,
            Rate = reader.ReadDecimal(body, "rate").Value,
            Note = reader.ReadString(body, "note").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the date range of a scan.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ScanIntercompanyTransactionsCommand> ScanAsync(Guid groupId, JsonElement body, IValidator<ScanIntercompanyTransactionsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ScanIntercompanyTransactionsCommand(groupId)
        {
            From = reader.ReadDateOnly(body, "from").Value,
            To = reader.ReadDateOnly(body, "to").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a mirror request.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MirrorIntercompanyTransactionCommand> MirrorAsync(Guid id, JsonElement body, IValidator<MirrorIntercompanyTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MirrorIntercompanyTransactionCommand(id)
        {
            Mode = reader.ReadString(body, "mode").Value,
            ExpectedVersion = reader.ReadInt(body, "expected_version").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a confirmation.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmIntercompanyTransactionCommand> ConfirmAsync(Guid id, JsonElement body, IValidator<ConfirmIntercompanyTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmIntercompanyTransactionCommand(id)
        {
            ExpectedVersion = reader.ReadInt(body, "expected_version").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a reversal.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReverseIntercompanyTransactionCommand> ReverseAsync(Guid id, JsonElement body, IValidator<ReverseIntercompanyTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReverseIntercompanyTransactionCommand(id)
        {
            Reason = reader.ReadString(body, "reason").Value,
            ExpectedVersion = reader.ReadInt(body, "expected_version").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a payment sync.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SyncIntercompanyPaymentCommand> SyncPaymentAsync(Guid id, JsonElement body, IValidator<SyncIntercompanyPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SyncIntercompanyPaymentCommand(id)
        {
            ExpectedVersion = reader.ReadInt(body, "expected_version").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a netting proposal.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ProposeIntercompanyNettingCommand> NettingAsync(Guid groupId, JsonElement body, IValidator<ProposeIntercompanyNettingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ProposeIntercompanyNettingCommand(groupId)
        {
            EntityATenantId = reader.ReadGuid(body, "entity_a_tenant_id").Value,
            EntityBTenantId = reader.ReadGuid(body, "entity_b_tenant_id").Value,
            AsOfDate = reader.ReadDateOnly(body, "as_of_date").Value,
            Currency = reader.ReadString(body, "currency").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a netting confirmation.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmIntercompanyNettingCommand> ConfirmNettingAsync(Guid id, JsonElement body, IValidator<ConfirmIntercompanyNettingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmIntercompanyNettingCommand(id)
        {
            ExpectedVersion = reader.ReadInt(body, "expected_version").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a netting cancellation.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelIntercompanyNettingCommand> CancelNettingAsync(Guid id, JsonElement body, IValidator<CancelIntercompanyNettingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelIntercompanyNettingCommand(id)
        {
            Reason = reader.ReadString(body, "reason").Value,
            ExpectedVersion = reader.ReadInt(body, "expected_version").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a reconciliation run.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunIntercompanyReconciliationCommand> ReconciliationAsync(Guid groupId, JsonElement body, IValidator<RunIntercompanyReconciliationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunIntercompanyReconciliationCommand(groupId)
        {
            AsOfDate = reader.ReadDateOnly(body, "as_of_date").Value,
            AutoMatch = reader.ReadBoolean(body, "auto_match").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual match.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MatchIntercompanyItemCommand> MatchAsync(Guid id, JsonElement body, IValidator<MatchIntercompanyItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MatchIntercompanyItemCommand(id)
        {
            CounterpartDocumentId = reader.ReadGuid(body, "counterpart_document_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a dispute.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DisputeIntercompanyItemCommand> DisputeAsync(Guid id, JsonElement body, IValidator<DisputeIntercompanyItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DisputeIntercompanyItemCommand(id)
        {
            Reason = reader.ReadString(body, "reason").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a write off.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<WriteOffIntercompanyItemCommand> WriteOffAsync(Guid id, JsonElement body, IValidator<WriteOffIntercompanyItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new WriteOffIntercompanyItemCommand(id)
        {
            Reason = reader.ReadString(body, "reason").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an adjustment.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AdjustIntercompanyItemCommand> AdjustAsync(Guid id, JsonElement body, IValidator<AdjustIntercompanyItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AdjustIntercompanyItemCommand(id)
        {
            Reason = reader.ReadString(body, "reason").Value,
            AdjustmentAmount = reader.ReadDecimal(body, "adjustment_amount").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a workflow advance.</summary>
    /// <param name="runId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AdvanceIntercompanyRunCommand> AdvanceRunAsync(Guid runId, JsonElement body, IValidator<AdvanceIntercompanyRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AdvanceIntercompanyRunCommand(runId)
        {
            To = reader.ReadString(body, "to").Value,
            ExpectedVersion = reader.ReadInt(body, "expected_version").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a reopening.</summary>
    /// <param name="runId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReopenIntercompanyRunCommand> ReopenRunAsync(Guid runId, JsonElement body, IValidator<ReopenIntercompanyRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReopenIntercompanyRunCommand(runId)
        {
            Reason = reader.ReadString(body, "reason").Value,
            ExpectedVersion = reader.ReadInt(body, "expected_version").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual adjustment; the errors of a line are reported as "lines.index.field".</summary>
    /// <param name="runId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateIntercompanyManualAdjustmentCommand> ManualAdjustmentAsync(Guid runId, JsonElement body, IValidator<CreateIntercompanyManualAdjustmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateIntercompanyManualAdjustmentCommand(runId)
        {
            Reference = reader.ReadString(body, "reference").Value,
            Reason = reader.ReadString(body, "reason").Value,
            Lines = reader.ReadArray(body, "lines").Value?.Select((line, index) => ManualLine(reader, line, index)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the filters of the elimination journal.</summary>
    /// <param name="runId">The route identifier.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetIntercompanyEliminationLedgerQuery EliminationLedger(Guid runId, IQueryCollection query)
    {
        var reader = new QueryReader(query);
        return new GetIntercompanyEliminationLedgerQuery(runId)
        {
            Type = reader.ReadText("type"),
            EntityTenantId = reader.ReadGuid("entity_tenant_id"),
        };
    }

    /// <summary>Reads the fiscal period of a scope validation.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetIntercompanyGroupScopeValidationQuery ScopeValidation(Guid groupId, IQueryCollection query)
    {
        var reader = new QueryReader(query);
        return new GetIntercompanyGroupScopeValidationQuery(groupId, reader.ReadGuid("fiscal_period_id"));
    }

    /// <summary>Reads the filters of the items of a batch.</summary>
    /// <param name="id">The route identifier.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetIntercompanyReconciliationBatchQuery Batch(Guid id, IQueryCollection query)
    {
        var reader = new QueryReader(query);
        return new GetIntercompanyReconciliationBatchQuery(id)
        {
            AnomalyType = reader.ReadText("anomaly_type"),
            Status = reader.ReadText("status"),
            EntityATenantId = reader.ReadGuid("entity_a_tenant_id"),
            EntityBTenantId = reader.ReadGuid("entity_b_tenant_id"),
        };
    }

    /// <summary>Reads the filters of the period rate list.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListIntercompanyPeriodRatesQuery PeriodRates(Guid groupId, IQueryCollection query)
    {
        var reader = new QueryReader(query);
        return new ListIntercompanyPeriodRatesQuery(groupId)
        {
            Currency = reader.ReadText("currency"),
            RateType = reader.ReadText("rate_type"),
            PeriodEnd = reader.ReadDate("period_end"),
        };
    }

    /// <summary>Reads the filters of the transaction list.</summary>
    /// <param name="groupId">The route identifier.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListIntercompanyTransactionsQuery Transactions(Guid groupId, IQueryCollection query)
    {
        var reader = new QueryReader(query);
        return new ListIntercompanyTransactionsQuery(groupId, GridRequestReader.Read(query))
        {
            Status = reader.ReadText("status"),
            PaymentStatus = reader.ReadText("payment_status"),
            SourceTenantId = reader.ReadGuid("source_tenant_id"),
            MirrorTenantId = reader.ReadGuid("mirror_tenant_id"),
        };
    }

    /// <summary>Reads a package request.</summary>
    /// <param name="runId">The route identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateIntercompanyPackageCommand> PackageAsync(Guid runId, JsonElement body, IValidator<GenerateIntercompanyPackageCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateIntercompanyPackageCommand(runId)
        {
            Standard = reader.ReadString(body, "standard").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the filters of the statements.</summary>
    /// <param name="runId">The route identifier.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetIntercompanyStatementsQuery Statements(Guid runId, IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new GetIntercompanyStatementsQuery(runId) { Standard = Filter(query, "standard"), Statement = Filter(query, "statement") };
    }

    /// <summary>Reads the filters of the cash flow statement.</summary>
    /// <param name="runId">The route identifier.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetIntercompanyCashFlowQuery CashFlow(Guid runId, IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new GetIntercompanyCashFlowQuery(runId) { Standard = Filter(query, "standard"), Statement = Filter(query, "statement") };
    }

    private static string? Filter(IQueryCollection query, string key)
    {
        var value = query[key].ToString();
        return value.Length == 0 ? null : value;
    }

    private static IntercompanyManualLineInput ManualLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new IntercompanyManualLineInput
        {
            EntityTenantId = reader.ReadGuid(line, "entity_tenant_id", prefix + "entity_tenant_id").Value,
            AccountCode = reader.ReadString(line, "account_code", prefix + "account_code").Value,
            AccountName = reader.ReadString(line, "account_name", prefix + "account_name").Value,
            AccountType = reader.ReadString(line, "account_type", prefix + "account_type").Value,
            Debit = reader.ReadDecimal(line, "debit", prefix + "debit").Value,
            Credit = reader.ReadDecimal(line, "credit", prefix + "credit").Value,
        };
    }
}
