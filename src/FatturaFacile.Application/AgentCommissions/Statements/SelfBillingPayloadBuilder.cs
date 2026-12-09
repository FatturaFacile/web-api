// <copyright file="SelfBillingPayloadBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Builds the data of the commission invoice of an agent (parcella) or of the self-billing document (autofattura provvigionale):
/// the figures of the statement and the numbering, ready for the invoicing flow. No fiscal document is transmitted from here.
/// </summary>
public static class SelfBillingPayloadBuilder
{
    /// <summary>The kind of document stored in the payload.</summary>
    public const string DocumentKind = "agent_commission_invoice";

    /// <summary>Builds the payload.</summary>
    /// <param name="statement">The approved statement.</param>
    /// <param name="profile">The agent profile.</param>
    /// <param name="representative">The sales representative of the agent, when it still exists.</param>
    /// <param name="number">The number of the document.</param>
    /// <param name="date">The date of the document.</param>
    /// <param name="lines">The lines of the statement.</param>
    /// <returns>The payload.</returns>
    public static JsonElement Build(Statement statement, AgentProfile profile, SalesRepresentative? representative, string number, DateOnly date, IReadOnlyList<StatementLine> lines)
    {
        ArgumentNullException.ThrowIfNull(statement);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(lines);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["document_kind"] = DocumentKind,
            ["number"] = number,
            ["date"] = Day(date),
            ["currency"] = statement.Currency,
            ["statement_number"] = statement.Number,
            ["period"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Day(statement.PeriodStart), ["to"] = Day(statement.PeriodEnd) },
            ["agent"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["name"] = representative?.Name,
                ["email"] = representative?.Email,
                ["fiscal_regime"] = profile.FiscalRegime,
                ["enasarco_registration_number"] = profile.EnasarcoRegistrationNumber,
            },
            ["taxable_amount"] = Money(statement.GrossCommission),
            ["vat_rate"] = StatementSnapshot.FiscalRate(statement.FiscalSnapshot, "vat_rate"),
            ["vat_amount"] = Money(statement.VatAmount),
            ["document_total"] = Money(statement.GrossCommission + statement.VatAmount),
            ["enasarco_agent"] = Money(statement.EnasarcoAgent),
            ["withholding_base"] = Money(statement.WithholdingBase),
            ["withholding_rate"] = StatementSnapshot.FiscalRate(statement.FiscalSnapshot, "withholding_rate"),
            ["withholding_amount"] = Money(statement.WithholdingAmount),
            ["net_payable"] = Money(statement.NetPayable),
            ["lines"] = lines
                .Select(line => new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["invoice_number"] = line.InvoiceNumber,
                    ["base_amount"] = Money(line.BaseAmount),
                    ["commission_amount"] = Money(line.CommissionAmount),
                })
                .ToList(),
        };
        return JsonSerializer.SerializeToElement(payload);
    }

    private static string Day(DateOnly date) => date.ToString(QueryText.DateFormat, CultureInfo.InvariantCulture);

    private static string Money(decimal value) => DecimalText.Format(value, DecimalText.AmountScale);
}
