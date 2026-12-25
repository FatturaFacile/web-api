// <copyright file="CorporateGroupOperationsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Domain.CorporateGroup;
using FluentValidation;

namespace FatturaFacile.Api.CorporateGroup;

/// <summary>Reads the bodies of the intercompany and consolidation requests of the corporate group.</summary>
public static class CorporateGroupOperationsPayload
{
    /// <summary>Reads a new intercompany operation.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordIntercompanyTransactionCommand> TransactionAsync(
        JsonElement body,
        IValidator<RecordIntercompanyTransactionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordIntercompanyTransactionCommand
        {
            SellerCompanyId = reader.ReadGuid(body, "seller_company_id").Value,
            BuyerCompanyId = reader.ReadGuid(body, "buyer_company_id").Value,
            TransactionType = reader.ReadString(body, "transaction_type").Value,
            TransactionDate = reader.ReadDateOnly(body, "transaction_date").Value,
            Currency = reader.ReadString(body, "currency").Value,
            NetAmount = reader.ReadDecimal(body, "net_amount").Value,
            TaxAmount = reader.ReadDecimal(body, "tax_amount").Value,
            Description = reader.ReadString(body, "description").Value,
            Reference = reader.ReadString(body, "reference").Value,
            Lines = Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a cancellation; the body is optional.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelIntercompanyTransactionCommand> CancellationAsync(
        Guid id,
        JsonElement? body,
        IValidator<CancelIntercompanyTransactionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = body is { ValueKind: JsonValueKind.Object } sent
            ? new CancelIntercompanyTransactionCommand
            {
                Id = id,
                ReversalDate = reader.ReadDateOnly(sent, "reversal_date").Value,
                Reason = reader.ReadString(sent, "reason").Value,
            }
            : new CancelIntercompanyTransactionCommand { Id = id };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a consolidation request.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunConsolidationCommand> ConsolidationAsync(
        JsonElement body,
        IValidator<RunConsolidationCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var ids = reader.ReadNullableGuidList(body, "company_ids").Value;
        var command = new RunConsolidationCommand
        {
            Name = reader.ReadString(body, "name").Value,
            PeriodStart = reader.ReadDateOnly(body, "period_start").Value,
            PeriodEnd = reader.ReadDateOnly(body, "period_end").Value,
            CompanyIds = ids is null ? null : [.. ids.Select(id => id ?? Guid.Empty)],
            GroupCurrency = reader.ReadString(body, "group_currency").Value,
            ExchangeRates = reader.ReadDecimalMap(body, "exchange_rates").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static List<CorporateIntercompanyDocumentLine>? Lines(JsonFieldReader reader, JsonElement body)
    {
        return reader.ReadArray(body, "lines").Value is { } items
            ? [.. items.Select((item, index) => Line(reader, item, string.Create(CultureInfo.InvariantCulture, $"lines.{index}.")))]
            : null;
    }

    private static CorporateIntercompanyDocumentLine Line(JsonFieldReader reader, JsonElement item, string prefix) => new(
        reader.ReadString(item, "description", prefix + "description").Value ?? string.Empty,
        reader.ReadDecimal(item, "quantity", prefix + "quantity").Value ?? 0m,
        reader.ReadDecimal(item, "unit_price", prefix + "unit_price").Value ?? -1m);
}
