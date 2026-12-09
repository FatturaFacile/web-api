// <copyright file="StatementReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Reads statements with their lines and the name of their agent.
/// </summary>
/// <param name="statements">The statements.</param>
/// <param name="lines">The statement lines.</param>
/// <param name="profiles">The agent profiles.</param>
/// <param name="representatives">The sales representatives.</param>
public sealed class StatementReader(
    IRepository<Statement> statements,
    IRepository<StatementLine> lines,
    IRepository<AgentProfile> profiles,
    IRepository<SalesRepresentative> representatives)
{
    /// <summary>Gets a statement of the active tenant.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement that was found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such statement.</exception>
    public async Task<Statement> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        (await statements.ListAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false)).SingleOrDefault()
        ?? throw StatementErrors.Statement();

    /// <summary>Gets the agent profile a request points to.</summary>
    /// <param name="id">The agent profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">There is no such profile in the company.</exception>
    public async Task<AgentProfile> RequireAgentAsync(Guid id, CancellationToken cancellationToken) =>
        (await profiles.ListAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false)).SingleOrDefault()
        ?? throw AgentCommissionsErrors.Selection(StatementErrors.AgentInvalid, "agent_profile_id");

    /// <summary>Gets the lines of a statement, by invoice date.</summary>
    /// <param name="statementId">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<StatementLine>> LinesOfAsync(Guid statementId, CancellationToken cancellationToken) =>
        [
            .. (await lines.ListAsync(l => l.StatementId == statementId, cancellationToken).ConfigureAwait(false))
                .OrderBy(l => l.InvoiceDate)
                .ThenBy(l => l.Id.ToString(), StringComparer.Ordinal),
        ];

    /// <summary>Gets the sales representative and the profile of an agent.</summary>
    /// <param name="agentProfileId">The agent profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile and its sales representative; either may be missing.</returns>
    public async Task<(AgentProfile? Profile, SalesRepresentative? Representative)> AgentOfAsync(Guid agentProfileId, CancellationToken cancellationToken)
    {
        var profile = (await profiles.ListAsync(p => p.Id == agentProfileId, cancellationToken).ConfigureAwait(false)).SingleOrDefault();
        if (profile is null)
        {
            return (null, null);
        }

        var representative = (await representatives.ListAsync(r => r.Id == profile.SalesRepresentativeId, cancellationToken).ConfigureAwait(false)).SingleOrDefault();
        return (profile, representative);
    }

    /// <summary>Gets the answer for a statement, with its lines and its agent.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such statement.</exception>
    public async Task<StatementDto> ShowAsync(Guid id, CancellationToken cancellationToken) =>
        await ShowAsync(await RequireAsync(id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Gets the answer for a loaded statement, with its lines and its agent.</summary>
    /// <param name="statement">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<StatementDto> ShowAsync(Statement statement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return ShowCoreAsync(statement, cancellationToken);
    }

    /// <summary>Gets the answers for statements, without their lines.</summary>
    /// <param name="rows">The statements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers in the same order.</returns>
    public Task<IReadOnlyList<StatementDto>> ListAsync(IReadOnlyList<Statement> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ListCoreAsync(rows, cancellationToken);
    }

    private async Task<IReadOnlyList<StatementDto>> ListCoreAsync(IReadOnlyList<Statement> rows, CancellationToken cancellationToken)
    {
        var profileIds = rows.Select(s => s.AgentProfileId).Distinct().ToList();
        var found = profileIds.Count == 0 ? [] : await profiles.ListAsync(p => profileIds.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var representativeIds = found.Select(p => p.SalesRepresentativeId).Distinct().ToList();
        var people = representativeIds.Count == 0
            ? []
            : await representatives.ListAsync(r => representativeIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(statement =>
            {
                var profile = found.FirstOrDefault(p => p.Id == statement.AgentProfileId);
                var representative = profile is null ? null : people.FirstOrDefault(r => r.Id == profile.SalesRepresentativeId);
                return StatementDto.From(statement, profile, representative, lines: null);
            }),
        ];
    }

    private async Task<StatementDto> ShowCoreAsync(Statement statement, CancellationToken cancellationToken)
    {
        var (profile, representative) = await AgentOfAsync(statement.AgentProfileId, cancellationToken).ConfigureAwait(false);
        var rows = await LinesOfAsync(statement.Id, cancellationToken).ConfigureAwait(false);
        return StatementDto.From(statement, profile, representative, [.. rows.Select(StatementLineDto.From)]);
    }
}
