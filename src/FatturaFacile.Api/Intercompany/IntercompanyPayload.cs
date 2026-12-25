// <copyright file="IntercompanyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
}
