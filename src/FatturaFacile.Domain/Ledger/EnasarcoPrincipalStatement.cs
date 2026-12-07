// <copyright file="EnasarcoPrincipalStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The ENASARCO statement of the principal for one agent and one quarter (table "enasarco_principal_statements", Laravel
/// "EnasarcoPrincipalStatement"): the commissions, the part subject to the contribution after the annual ceiling, the share
/// withheld from the agent and the share the principal bears.
/// </summary>
public sealed class EnasarcoPrincipalStatement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the agent type.
    /// </summary>
    public const int AgentTypeMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="EnasarcoPrincipalStatement"/> class.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter (1 to 4).</param>
    /// <param name="contactId">The agent.</param>
    /// <param name="agentType">The agent type.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quarter is not between 1 and 4.</exception>
    public EnasarcoPrincipalStatement(int year, int quarter, Guid contactId, string agentType)
    {
        if (quarter is < 1 or > 4)
        {
            throw new ArgumentOutOfRangeException(nameof(quarter), quarter, "The quarter must be between 1 and 4.");
        }

        Year = year;
        Quarter = quarter;
        ContactId = contactId;
        AgentType = CatalogText.Required(agentType, AgentTypeMaxLength, nameof(agentType));
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the year.
    /// </summary>
    public int Year { get; }

    /// <summary>
    /// Gets the quarter.
    /// </summary>
    public int Quarter { get; }

    /// <summary>
    /// Gets the agent (a contact).
    /// </summary>
    public Guid ContactId { get; }

    /// <summary>
    /// Gets the agent type.
    /// </summary>
    public string AgentType { get; }

    /// <summary>
    /// Gets the label of the quarter, such as "2026-Q1".
    /// </summary>
    public string PeriodLabel => string.Create(CultureInfo.InvariantCulture, $"{Year:0000}-Q{Quarter}");

    /// <summary>
    /// Gets the number of invoices of the agent in the quarter.
    /// </summary>
    public int Documents { get; private set; }

    /// <summary>
    /// Gets the commissions of the quarter.
    /// </summary>
    public decimal Commissions { get; private set; }

    /// <summary>
    /// Gets the commissions of the earlier quarters of the year that were subject to the contribution.
    /// </summary>
    public decimal SubjectBefore { get; private set; }

    /// <summary>
    /// Gets the commissions of the quarter that are subject to the contribution.
    /// </summary>
    public decimal SubjectBase { get; private set; }

    /// <summary>
    /// Gets the annual ceiling that applied.
    /// </summary>
    public decimal AnnualCeiling { get; private set; }

    /// <summary>
    /// Gets the contribution rate in percent that applied.
    /// </summary>
    public decimal RatePercent { get; private set; }

    /// <summary>
    /// Gets the share of the agent in percent that applied.
    /// </summary>
    public decimal AgentSharePercent { get; private set; }

    /// <summary>
    /// Gets the contribution withheld from the agent.
    /// </summary>
    public decimal AgentWithheld { get; private set; }

    /// <summary>
    /// Gets the contribution the principal bears.
    /// </summary>
    public decimal PrincipalAmount { get; private set; }

    /// <summary>
    /// Gets the total contribution due to the foundation.
    /// </summary>
    public decimal TotalDue { get; private set; }

    /// <summary>
    /// Gets the entry of the ledger the principal share was booked in.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the figures of the statement.
    /// </summary>
    /// <param name="documents">The number of invoices.</param>
    /// <param name="commissions">The commissions of the quarter.</param>
    /// <param name="parameter">The parameters that applied.</param>
    /// <param name="contribution">The contribution that was calculated.</param>
    /// <param name="subjectBefore">The commissions of the earlier quarters that were subject to the contribution.</param>
    public void Apply(int documents, decimal commissions, EnasarcoParameter parameter, EnasarcoContribution contribution, decimal subjectBefore)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        ArgumentNullException.ThrowIfNull(contribution);
        Documents = documents;
        Commissions = commissions;
        SubjectBefore = subjectBefore;
        SubjectBase = contribution.SubjectBase;
        AnnualCeiling = parameter.AnnualCeiling;
        RatePercent = parameter.RatePercent;
        AgentSharePercent = parameter.AgentSharePercent;
        AgentWithheld = contribution.AgentWithheld;
        PrincipalAmount = contribution.PrincipalAmount;
        TotalDue = contribution.TotalDue;
    }

    /// <summary>
    /// Links the entry of the ledger the principal share was booked in.
    /// </summary>
    /// <param name="journalEntryId">The entry.</param>
    public void AttachJournal(Guid journalEntryId) => JournalEntryId = journalEntryId;
}
