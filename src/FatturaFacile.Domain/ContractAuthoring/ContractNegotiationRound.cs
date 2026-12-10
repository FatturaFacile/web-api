// <copyright file="ContractNegotiationRound.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// A negotiation round of a contract: opened with a draft sent out, closed with an outcome (table
/// "contract_negotiation_rounds"). A contract has one open round at a time.
/// </summary>
public sealed class ContractNegotiationRound : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The state of a round in progress.</summary>
    public const string OpenStatus = "open";

    /// <summary>The state of a round that ended.</summary>
    public const string ClosedStatus = "closed";

    /// <summary>Longest summary.</summary>
    public const int SummaryMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractNegotiationRound"/> class.
    /// </summary>
    /// <param name="contractKind">The kind of contract, see <see cref="ContractKinds"/>.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="roundNo">The number of the round, starting at 1.</param>
    /// <param name="summary">The opening summary, or null.</param>
    /// <param name="openedBy">The user who opened the round, or null.</param>
    public ContractNegotiationRound(string contractKind, Guid contractId, int roundNo, string? summary, Guid? openedBy)
    {
        ContractKind = ContractKinds.All.Contains(contractKind, StringComparer.Ordinal)
            ? contractKind
            : throw new ArgumentOutOfRangeException(nameof(contractKind), contractKind, "The value is not accepted.");
        ContractId = contractId;
        RoundNo = roundNo;
        Summary = CatalogText.Optional(summary, SummaryMaxLength, nameof(summary));
        OpenedBy = openedBy;
        Status = OpenStatus;
    }

    /// <summary>Initializes a new instance of the <see cref="ContractNegotiationRound"/> class for the persistence layer.</summary>
    private ContractNegotiationRound()
    {
        ContractKind = string.Empty;
        Status = OpenStatus;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of contract.</summary>
    public string ContractKind { get; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the number of the round.</summary>
    public int RoundNo { get; }

    /// <summary>Gets the state: "open" or "closed".</summary>
    public string Status { get; private set; }

    /// <summary>Gets how the round ended, see <see cref="ContractRoundOutcomes"/>.</summary>
    public string? Outcome { get; private set; }

    /// <summary>Gets the summary.</summary>
    public string? Summary { get; private set; }

    /// <summary>Gets the user who opened the round.</summary>
    public Guid? OpenedBy { get; private set; }

    /// <summary>Gets when the round was closed.</summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>Gets a value indicating whether the round is in progress.</summary>
    public bool IsOpen => string.Equals(Status, OpenStatus, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Closes the round with an outcome.</summary>
    /// <param name="outcome">How the round ended, see <see cref="ContractRoundOutcomes"/>.</param>
    /// <param name="closingSummary">A summary that replaces the opening one, or null to keep it.</param>
    /// <param name="at">When the round is closed.</param>
    /// <exception cref="ArgumentOutOfRangeException">The outcome is not one of <see cref="ContractRoundOutcomes"/>.</exception>
    public void Close(string outcome, string? closingSummary, DateTime at)
    {
        Outcome = ContractRoundOutcomes.All.Contains(outcome, StringComparer.Ordinal)
            ? outcome
            : throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "The value is not accepted.");
        Summary = closingSummary is null ? Summary : CatalogText.Optional(closingSummary, SummaryMaxLength, nameof(closingSummary));
        Status = ClosedStatus;
        ClosedAt = at;
    }
}
