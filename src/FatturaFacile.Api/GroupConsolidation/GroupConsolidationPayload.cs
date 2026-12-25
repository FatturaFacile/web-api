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
}
