// <copyright file="StatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// A commission statement as the client sees it (Laravel "StatementResource").
/// </summary>
/// <param name="Id">The statement.</param>
/// <param name="Number">The number.</param>
/// <param name="AgentProfileId">The agent profile.</param>
/// <param name="AgentName">The name of the sales representative of the agent.</param>
/// <param name="AgentEmail">The e-mail address of the sales representative.</param>
/// <param name="SettlementChannel">How the agent is paid.</param>
/// <param name="PeriodType">The kind of period.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Status">The status.</param>
/// <param name="Currency">The currency.</param>
/// <param name="BaseTotal">The net amount of the direct lines, as text with two decimals.</param>
/// <param name="OwnCommissionTotal">The direct commissions, as text with two decimals.</param>
/// <param name="OverrideCommissionTotal">The commissions from sub-agents, as text with two decimals.</param>
/// <param name="ClawbackTotal">The reversals and credit notes, as text with two decimals.</param>
/// <param name="GrossCommission">The gross commissions, as text with two decimals.</param>
/// <param name="EnasarcoBase">The commissions subject to Enasarco, as text with two decimals.</param>
/// <param name="EnasarcoAgent">The Enasarco contribution of the agent, as text with two decimals.</param>
/// <param name="EnasarcoCompany">The Enasarco contribution of the company, as text with two decimals.</param>
/// <param name="FirrAccrual">The FIRR accrued, as text with two decimals.</param>
/// <param name="WithholdingBase">The base of the withholding tax, as text with two decimals.</param>
/// <param name="WithholdingAmount">The withholding tax, as text with two decimals.</param>
/// <param name="VatAmount">The VAT, as text with two decimals.</param>
/// <param name="NetPayable">The net cash due to the agent, as text with two decimals.</param>
/// <param name="BlockedAmount">The commission that waits for a reconciled collection, as text with two decimals.</param>
/// <param name="MassimaleReached">Whether the yearly Enasarco ceiling was reached.</param>
/// <param name="ApprovedAt">When the statement was approved.</param>
/// <param name="SelfBillingNumber">The number of the commission invoice.</param>
/// <param name="SelfBillingDate">The date of the commission invoice.</param>
/// <param name="SelfBillingPayload">The data of the commission invoice.</param>
/// <param name="PaidAt">When the statement was paid.</param>
/// <param name="PaymentReference">The payment reference.</param>
/// <param name="SentAt">When the statement was sent to the agent.</param>
/// <param name="SentTo">The address the statement was sent to.</param>
/// <param name="SentCount">How many times the statement was sent.</param>
/// <param name="Lines">The lines; the listing leaves them out.</param>
public sealed record StatementDto(
    Guid Id,
    string Number,
    Guid AgentProfileId,
    string? AgentName,
    string? AgentEmail,
    string? SettlementChannel,
    string PeriodType,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Status,
    string Currency,
    string BaseTotal,
    string OwnCommissionTotal,
    string OverrideCommissionTotal,
    string ClawbackTotal,
    string GrossCommission,
    string EnasarcoBase,
    string EnasarcoAgent,
    string EnasarcoCompany,
    string FirrAccrual,
    string WithholdingBase,
    string WithholdingAmount,
    string VatAmount,
    string NetPayable,
    string BlockedAmount,
    bool MassimaleReached,
    DateTime? ApprovedAt,
    string? SelfBillingNumber,
    DateOnly? SelfBillingDate,
    JsonElement? SelfBillingPayload,
    DateTime? PaidAt,
    string? PaymentReference,
    DateTime? SentAt,
    string? SentTo,
    int SentCount,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<StatementLineDto>? Lines)
{
    /// <summary>Builds the answer for a statement.</summary>
    /// <param name="statement">The statement.</param>
    /// <param name="profile">The agent profile.</param>
    /// <param name="representative">The sales representative of the agent.</param>
    /// <param name="lines">The lines, or <see langword="null"/> to leave them out.</param>
    /// <returns>The answer.</returns>
    public static StatementDto From(Statement statement, AgentProfile? profile, SalesRepresentative? representative, IReadOnlyList<StatementLineDto>? lines)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return new StatementDto(
            statement.Id,
            statement.Number,
            statement.AgentProfileId,
            representative?.Name,
            representative?.Email,
            profile?.SettlementChannel,
            statement.PeriodType,
            statement.PeriodStart,
            statement.PeriodEnd,
            statement.Status,
            statement.Currency,
            Money(statement.BaseTotal),
            Money(statement.OwnCommissionTotal),
            Money(statement.OverrideCommissionTotal),
            Money(statement.ClawbackTotal),
            Money(statement.GrossCommission),
            Money(statement.EnasarcoBase),
            Money(statement.EnasarcoAgent),
            Money(statement.EnasarcoCompany),
            Money(statement.FirrAccrual),
            Money(statement.WithholdingBase),
            Money(statement.WithholdingAmount),
            Money(statement.VatAmount),
            Money(statement.NetPayable),
            Money(statement.BlockedAmount),
            statement.MassimaleReached,
            statement.ApprovedAt,
            statement.SelfBillingNumber,
            statement.SelfBillingDate,
            statement.SelfBillingPayload,
            statement.PaidAt,
            statement.PaymentReference,
            statement.SentAt,
            statement.SentTo,
            statement.SentCount,
            lines);
    }

    private static string Money(decimal value) => DecimalText.Format(value, DecimalText.AmountScale);
}
