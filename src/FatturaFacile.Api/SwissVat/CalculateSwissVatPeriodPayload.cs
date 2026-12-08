// <copyright file="CalculateSwissVatPeriodPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissVat.Returns;
using FluentValidation;

namespace FatturaFacile.Api.SwissVat;

/// <summary>
/// Reads the body of "POST /api/v1/swiss-vat/returns/calculate" (Laravel "CalculateSwissVatReturnRequest"): the period, the optional
/// method and basis and the optional sales lines, purchase lines and other flows. A value of the wrong JSON type is a 422 on its
/// field (for a line, keyed like "sales_lines.0.net_amount").
/// </summary>
public sealed class CalculateSwissVatPeriodPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CalculateSwissVatPeriodCommand _command;

    private CalculateSwissVatPeriodPayload(JsonFieldReader reader, CalculateSwissVatPeriodCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Parses the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static CalculateSwissVatPeriodPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CalculateSwissVatPeriodCommand
        {
            FiscalYear = reader.ReadInt(body, "fiscal_year").Value,
            PeriodType = reader.ReadString(body, "period_type").Value,
            PeriodNumber = reader.ReadInt(body, "period_number").Value,
            AccountingMethod = reader.ReadString(body, "accounting_method").Value,
            ConsiderationBasis = reader.ReadString(body, "consideration_basis").Value,
            SalesLines = Items(reader, body, "sales_lines", SaleLine),
            PurchaseLines = Items(reader, body, "purchase_lines", PurchaseLine),
            OtherFlows = OtherFlowsOf(reader, body),
            ReductionsBox235 = reader.ReadDecimal(body, "reductions_box_235").Value,
        };
        return new CalculateSwissVatPeriodPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with every field error at once when a value has the wrong JSON type.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CalculateSwissVatPeriodCommand> ToCommandAsync(IValidator<CalculateSwissVatPeriodCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);

    private static IReadOnlyList<T>? Items<T>(JsonFieldReader reader, JsonElement body, string name, Func<JsonFieldReader, JsonElement, string, T> read)
    {
        var items = reader.ReadArray(body, name).Value;
        return items?.Select((item, index) => read(reader, item, string.Create(CultureInfo.InvariantCulture, $"{name}.{index}."))).ToList();
    }

    /// <summary>
    /// Reads the other flows. Laravel accepts any array here and only reads the two box keys.
    /// </summary>
    /// <param name="reader">The field reader.</param>
    /// <param name="body">The request body.</param>
    /// <returns>The amounts, when an object was sent.</returns>
    private static SwissVatOtherFlowsData? OtherFlowsOf(JsonFieldReader reader, JsonElement body) =>
        reader.ReadStructure(body, "other_flows").Value is { ValueKind: JsonValueKind.Object } flows
            ? new SwissVatOtherFlowsData(
                reader.ReadDecimal(flows, "box_900", "other_flows.box_900").Value,
                reader.ReadDecimal(flows, "box_910", "other_flows.box_910").Value)
            : null;

    private static SwissVatSaleLineData SaleLine(JsonFieldReader reader, JsonElement item, string prefix) => new(
        reader.ReadDecimal(item, "net_amount", prefix + "net_amount").Value,
        reader.ReadDecimal(item, "tax_rate", prefix + "tax_rate").Value,
        reader.ReadDecimal(item, "tax_amount", prefix + "tax_amount").Value,
        reader.ReadString(item, "exemption_type", prefix + "exemption_type").Value,
        reader.ReadString(item, "afc_box", prefix + "afc_box").Value,
        reader.ReadDecimal(item, "sss_rate", prefix + "sss_rate").Value,
        reader.ReadBoolean(item, "is_credit_note", prefix + "is_credit_note").Value ?? false);

    private static SwissVatPurchaseLineData PurchaseLine(JsonFieldReader reader, JsonElement item, string prefix) => new(
        reader.ReadDecimal(item, "net_amount", prefix + "net_amount").Value,
        reader.ReadDecimal(item, "input_vat_amount", prefix + "input_vat_amount").Value,
        reader.ReadString(item, "afc_box", prefix + "afc_box").Value,
        reader.ReadBoolean(item, "is_deductible", prefix + "is_deductible").Value);
}
