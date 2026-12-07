// <copyright file="ConsolidationWorkspace.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The working state of one consolidation run: the balances of the members and the adjustments and warnings the steps of the
/// consolidation add to them. The steps read the balances through the workspace and post their eliminations to it.
/// </summary>
/// <param name="runId">The run the rows belong to.</param>
/// <param name="inputs">The inputs of the run.</param>
public sealed class ConsolidationWorkspace(Guid runId, ConsolidationInputs inputs)
{
    private readonly List<ConsolidationRunBalance> _balances = [];
    private readonly List<ConsolidatedAdjustment> _adjustments = [];
    private readonly List<string> _warnings = [];

    /// <summary>
    /// Gets the run the rows belong to.
    /// </summary>
    public Guid RunId { get; } = runId;

    /// <summary>
    /// Gets the inputs of the run.
    /// </summary>
    public ConsolidationInputs Inputs { get; } = inputs ?? throw new ArgumentNullException(nameof(inputs));

    /// <summary>
    /// Gets the balances of the members.
    /// </summary>
    public IReadOnlyList<ConsolidationRunBalance> Balances => _balances;

    /// <summary>
    /// Gets the adjustments posted so far.
    /// </summary>
    public IReadOnlyList<ConsolidatedAdjustment> Adjustments => _adjustments;

    /// <summary>
    /// Gets the warnings raised so far.
    /// </summary>
    public IReadOnlyList<string> Warnings => _warnings;

    /// <summary>
    /// Adds the balance of an account of a member.
    /// </summary>
    /// <param name="balance">The balance.</param>
    public void AddBalance(ConsolidationRunBalance balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        _balances.Add(balance);
    }

    /// <summary>
    /// Finds the balance of an account of a member.
    /// </summary>
    /// <param name="tenantId">The member.</param>
    /// <param name="accountId">The account of the member.</param>
    /// <returns>The balance, or <see langword="null"/> when the account has none.</returns>
    public ConsolidationRunBalance? BalanceOf(Guid tenantId, Guid accountId) =>
        _balances.FirstOrDefault(b => b.MemberTenantId == tenantId && b.AccountId == accountId);

    /// <summary>
    /// Reads what an account of a member contributes to the consolidated figures: its group balance times the consolidated share.
    /// </summary>
    /// <param name="tenantId">The member.</param>
    /// <param name="accountId">The account of the member.</param>
    /// <returns>The contribution, 0 when the account has no balance.</returns>
    public decimal ContributionOf(Guid tenantId, Guid accountId) => BalanceOf(tenantId, accountId)?.Contribution ?? 0m;

    /// <summary>
    /// Finds the member input of a company.
    /// </summary>
    /// <param name="tenantId">The tenant of the company.</param>
    /// <returns>The member, or <see langword="null"/> when the company is not in the group.</returns>
    public ConsolidationMemberInput? MemberOf(Guid tenantId) => Inputs.Members.FirstOrDefault(m => m.Member.MemberTenantId == tenantId);

    /// <summary>
    /// Reads the name of a company.
    /// </summary>
    /// <param name="tenantId">The tenant of the company.</param>
    /// <returns>The name, or the identifier when the company is not in the group.</returns>
    public string NameOf(Guid tenantId) => MemberOf(tenantId)?.Name ?? tenantId.ToString();

    /// <summary>
    /// Raises a warning.
    /// </summary>
    /// <param name="message">The message.</param>
    public void Warn(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        _warnings.Add(message);
    }

    /// <summary>
    /// Posts an adjustment. Lines that are zero once rounded are left out; without a line nothing is posted.
    /// </summary>
    /// <param name="type">The type of the adjustment.</param>
    /// <param name="relationId">The intercompany relation, if any.</param>
    /// <param name="memberTenantId">The member the adjustment is about, if any.</param>
    /// <param name="description">The description.</param>
    /// <param name="lines">The lines.</param>
    /// <returns>The adjustment, or <see langword="null"/> when no line is left.</returns>
    public ConsolidatedAdjustment? Post(string type, Guid? relationId, Guid? memberTenantId, string description, IEnumerable<AdjustmentLineSpec> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var kept = lines.Where(l => !ConsolidationNumbers.IsZero(l.Net)).ToList();
        if (kept.Count == 0)
        {
            return null;
        }

        var amount = kept.Sum(l => Math.Max(ConsolidationNumbers.Amount(l.Net), 0m));
        var adjustment = new ConsolidationAdjustment(RunId, type, relationId, memberTenantId, description, amount);
        var rows = new List<ConsolidationAdjustmentLine>(kept.Count);
        foreach (var line in kept)
        {
            var net = ConsolidationNumbers.Amount(line.Net);
            rows.Add(new ConsolidationAdjustmentLine(RunId, adjustment.Id, rows.Count + 1, line.EntityTenantId, line.AccountCode, line.AccountName, line.AccountType, Math.Max(net, 0m), Math.Max(-net, 0m)));
        }

        var posted = new ConsolidatedAdjustment(adjustment, rows);
        _adjustments.Add(posted);
        return posted;
    }
}
