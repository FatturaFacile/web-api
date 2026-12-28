// <copyright file="GroupConsolidationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.GroupConsolidation;
using FluentValidation;

namespace FatturaFacile.Api.GroupConsolidation;

/// <summary>Reads the bodies of the requests of the group consolidation module.</summary>
public static class GroupConsolidationPayload
{
    /// <summary>Reads the body of <see cref="SavePerimeterCommand"/>.</summary>
    /// <param name="id">The perimeter to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePerimeterCommand> PerimeterAsync(Guid? id, JsonElement body, IValidator<SavePerimeterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePerimeterCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            HoldingTenantId = reader.ReadGuid(body, "holding_tenant_id"),
            PresentationCurrency = reader.ReadString(body, "presentation_currency"),
            AccountingStandard = reader.ReadString(body, "accounting_standard"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            PeriodStart = reader.ReadDateOnly(body, "period_start"),
            PeriodEnd = reader.ReadDateOnly(body, "period_end"),
            FxTolerance = reader.ReadDecimal(body, "fx_tolerance"),
            InTransitTolerance = reader.ReadDecimal(body, "in_transit_tolerance"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveLotCommand"/>.</summary>
    /// <param name="lotId">The lot to change; <see langword="null"/> to create one.</param>
    /// <param name="perimeterId">The perimeter of a new lot.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveLotCommand> LotAsync(Guid? lotId, Guid? perimeterId, JsonElement body, IValidator<SaveLotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveLotCommand
        {
            LotId = lotId,
            PerimeterId = perimeterId,
            Kind = reader.ReadString(body, "kind"),
            SellerNodeId = reader.ReadGuid(body, "seller_node_id"),
            BuyerNodeId = reader.ReadGuid(body, "buyer_node_id"),
            ItemReference = reader.ReadString(body, "item_reference"),
            LotReference = reader.ReadString(body, "lot_reference"),
            OriginalQuantity = reader.ReadDecimal(body, "original_quantity"),
            RemainingQuantity = reader.ReadDecimal(body, "remaining_quantity"),
            UnitTransferPrice = reader.ReadDecimal(body, "unit_transfer_price"),
            RemainingValue = reader.ReadDecimal(body, "remaining_value"),
            SellerCarryingValue = reader.ReadDecimal(body, "seller_carrying_value"),
            SellerMarginPct = reader.ReadDecimal(body, "seller_margin_pct"),
            UsefulLifeYears = reader.ReadInt(body, "useful_life_years"),
            YearsElapsed = reader.ReadDecimal(body, "years_elapsed"),
            BuyerTaxRatePct = reader.ReadDecimal(body, "buyer_tax_rate_pct"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordImpairmentCommand"/>.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="nodeId">The entity.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordImpairmentCommand> ImpairmentAsync(Guid perimeterId, Guid nodeId, JsonElement body, IValidator<RecordImpairmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordImpairmentCommand(
            perimeterId,
            nodeId,
            reader.ReadDecimal(body, "amount").Or(fallback: null),
            reader.ReadString(body, "reason").Or(fallback: null),
            reader.ReadInt(body, "fiscal_year").Or(fallback: null));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveOwnershipNodeCommand"/>.</summary>
    /// <param name="nodeId">The node to change; <see langword="null"/> to create one.</param>
    /// <param name="perimeterId">The perimeter of a new node.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveOwnershipNodeCommand> NodeAsync(Guid? nodeId, Guid? perimeterId, JsonElement body, IValidator<SaveOwnershipNodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveOwnershipNodeCommand
        {
            NodeId = nodeId,
            PerimeterId = perimeterId,
            ParentNodeId = reader.ReadGuid(body, "parent_node_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            CompanyTenantId = reader.ReadGuid(body, "company_tenant_id"),
            Country = reader.ReadString(body, "country"),
            FunctionalCurrency = reader.ReadString(body, "functional_currency"),
            DirectOwnershipPct = reader.ReadDecimal(body, "direct_ownership_pct"),
            ConsolidationMethod = reader.ReadString(body, "consolidation_method"),
            AcquisitionDate = reader.ReadDateOnly(body, "acquisition_date"),
            AcquisitionCost = reader.ReadDecimal(body, "acquisition_cost"),
            NetEquityAtAcquisition = reader.ReadDecimal(body, "net_equity_at_acquisition"),
            FairValueStepup = reader.ReadDecimal(body, "fair_value_stepup"),
            GoodwillPolicy = reader.ReadString(body, "goodwill_policy"),
            GoodwillAmortizationYears = reader.ReadInt(body, "goodwill_amortization_years"),
            TaxRatePct = reader.ReadDecimal(body, "tax_rate_pct"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ReplaceExchangeRatesCommand"/>.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReplaceExchangeRatesCommand> RatesAsync(Guid perimeterId, JsonElement body, IValidator<ReplaceExchangeRatesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        List<ExchangeRateInput>? rates = null;
        if (reader.ReadArray(body, "rates").Value is { } items)
        {
            rates = [];
            for (var index = 0; index < items.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"rates.{index}.");
                rates.Add(new ExchangeRateInput(
                    reader.ReadGuid(items[index], "node_id", prefix + "node_id").Value,
                    reader.ReadString(items[index], "currency", prefix + "currency").Value,
                    reader.ReadString(items[index], "rate_type", prefix + "rate_type").Value,
                    reader.ReadDecimal(items[index], "rate", prefix + "rate").Value,
                    reader.ReadDateOnly(items[index], "rate_date", prefix + "rate_date").Value));
            }
        }

        return reader.EnsureTypesAsync(new ReplaceExchangeRatesCommand(perimeterId, rates), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveAccountMappingsCommand"/>.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveAccountMappingsCommand> MappingsAsync(Guid perimeterId, JsonElement body, IValidator<SaveAccountMappingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        List<AccountMappingInput>? mappings = null;
        if (reader.ReadArray(body, "mappings").Value is { } items)
        {
            mappings = [];
            for (var index = 0; index < items.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"mappings.{index}.");
                mappings.Add(new AccountMappingInput(
                    reader.ReadGuid(items[index], "node_id", prefix + "node_id").Value,
                    reader.ReadString(items[index], "source_account_code", prefix + "source_account_code").Value,
                    reader.ReadString(items[index], "group_account_code", prefix + "group_account_code").Value,
                    reader.ReadString(items[index], "ic_tag", prefix + "ic_tag").Value,
                    reader.ReadGuid(items[index], "counterparty_node_id", prefix + "counterparty_node_id").Value));
            }
        }

        return reader.EnsureTypesAsync(new SaveAccountMappingsCommand(perimeterId, mappings), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateJournalCommand"/>.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateJournalCommand> JournalAsync(Guid perimeterId, JsonElement body, IValidator<CreateJournalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        List<JournalLineInput>? lines = null;
        if (reader.ReadArray(body, "lines").Value is { } items)
        {
            lines = [];
            for (var index = 0; index < items.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
                lines.Add(new JournalLineInput(
                    reader.ReadString(items[index], "account_code", prefix + "account_code").Value,
                    reader.ReadGuid(items[index], "node_id", prefix + "node_id").Value,
                    reader.ReadDecimal(items[index], "debit", prefix + "debit").Value,
                    reader.ReadDecimal(items[index], "credit", prefix + "credit").Value));
            }
        }

        var command = new CreateJournalCommand(perimeterId, reader.ReadString(body, "description").Value, reader.ReadString(body, "rationale").Value, lines);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ExecuteConsolidationCommand"/>.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExecuteConsolidationCommand> ExecuteAsync(Guid perimeterId, JsonElement body, IValidator<ExecuteConsolidationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExecuteConsolidationCommand(
            perimeterId,
            reader.ReadBoolean(body, "finalize").Value ?? false,
            reader.ReadBoolean(body, "translate_only").Value ?? false);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="FinalizePerimeterCommand"/>.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<FinalizePerimeterCommand> FinalizeAsync(Guid perimeterId, JsonElement body, IValidator<FinalizePerimeterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new FinalizePerimeterCommand(perimeterId, reader.ReadBoolean(body, "force").Value ?? false);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an uploaded file, never more than one byte beyond the accepted size.</summary>
    /// <param name="file">The file, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, empty without a file.</returns>
    public static async Task<ReadOnlyMemory<byte>> FileAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return ReadOnlyMemory<byte>.Empty;
        }

        var buffer = new byte[(int)Math.Min(file.Length, ImportPackageCommandValidator.MaxBytes + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return buffer;
    }
}
