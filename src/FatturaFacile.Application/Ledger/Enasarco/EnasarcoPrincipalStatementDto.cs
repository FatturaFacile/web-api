// <copyright file="EnasarcoPrincipalStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// An ENASARCO principal statement as the API returns it: the amounts are fixed-decimal texts.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="ContactId">The agent.</param>
/// <param name="AgentType">The agent type.</param>
/// <param name="Documents">The number of invoices of the agent.</param>
/// <param name="Commissions">The commissions of the quarter.</param>
/// <param name="SubjectBefore">The commissions of the earlier quarters that were subject to the contribution.</param>
/// <param name="SubjectBase">The commissions of the quarter that are subject to the contribution.</param>
/// <param name="AnnualCeiling">The annual ceiling that applied.</param>
/// <param name="RatePercent">The contribution rate that applied.</param>
/// <param name="AgentSharePercent">The share of the agent that applied.</param>
/// <param name="AgentWithheld">The contribution withheld from the agent.</param>
/// <param name="PrincipalAmount">The contribution the principal bears.</param>
/// <param name="TotalDue">The total contribution due.</param>
/// <param name="JournalEntryId">The entry of the ledger.</param>
public sealed record EnasarcoPrincipalStatementDto(
    Guid Id,
    int Year,
    int Quarter,
    Guid ContactId,
    string AgentType,
    int Documents,
    string Commissions,
    string SubjectBefore,
    string SubjectBase,
    string AnnualCeiling,
    string RatePercent,
    string AgentSharePercent,
    string AgentWithheld,
    string PrincipalAmount,
    string TotalDue,
    Guid? JournalEntryId)
{
    /// <summary>
    /// Builds the DTO of a statement.
    /// </summary>
    /// <param name="statement">The statement.</param>
    /// <returns>The DTO.</returns>
    public static EnasarcoPrincipalStatementDto From(EnasarcoPrincipalStatement statement)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return new EnasarcoPrincipalStatementDto(
            statement.Id,
            statement.Year,
            statement.Quarter,
            statement.ContactId,
            statement.AgentType,
            statement.Documents,
            VatSettlementDto.Two(statement.Commissions),
            VatSettlementDto.Two(statement.SubjectBefore),
            VatSettlementDto.Two(statement.SubjectBase),
            VatSettlementDto.Two(statement.AnnualCeiling),
            VatSettlementDto.Two(statement.RatePercent),
            VatSettlementDto.Two(statement.AgentSharePercent),
            VatSettlementDto.Two(statement.AgentWithheld),
            VatSettlementDto.Two(statement.PrincipalAmount),
            VatSettlementDto.Two(statement.TotalDue),
            statement.JournalEntryId);
    }
}
