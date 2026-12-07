// <copyright file="EnasarcoPrincipalStatementService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Generates the ENASARCO statements of the principal for a quarter (Laravel "EnasarcoPrincipalStatementService"). Each agent that
/// invoiced commissions in the quarter gets one statement: the commissions that fit under the annual ceiling (after what the
/// earlier quarters used) bear the contribution; the agent bears its share and the principal the rest, which is booked as an expense
/// against the payables account on the last day of the quarter. An agent that has a statement for the quarter is left as it is, so
/// the entry is never booked twice. The caller runs this in a transaction and saves the changes.
/// </summary>
/// <param name="parameters">The parameter repository.</param>
/// <param name="statements">The statement repository.</param>
/// <param name="reader">The commission reader.</param>
/// <param name="postingAccounts">The posting account resolver.</param>
/// <param name="posting">The journal posting service.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="actor">The acting user.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the generation: the parameters and statements it reads and writes and the services that book the principal share.")]
public sealed class EnasarcoPrincipalStatementService(
    IRepository<EnasarcoParameter> parameters,
    IRepository<EnasarcoPrincipalStatement> statements,
    EnasarcoCommissionReader reader,
    LedgerPostingAccounts postingAccounts,
    JournalPostingService posting,
    FiscalPeriodResolver periods,
    AccountingCurrency currency,
    ClosingActor actor)
{
    private const int MonthsPerQuarter = 3;

    /// <summary>
    /// Generates the statements of a quarter for the agents that do not have one.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter (1 to 4).</param>
    /// <param name="agentType">The agent type the statements are generated for.</param>
    /// <param name="otherAgentTypes">Other agent types whose parameters must exist as well.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every statement of the quarter, the earlier ones included.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The parameters of an agent type are missing, or no fiscal period contains the end of the quarter.</exception>
    public Task<IReadOnlyList<EnasarcoPrincipalStatement>> GenerateAsync(int year, int quarter, string agentType, IReadOnlyList<string> otherAgentTypes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agentType);
        ArgumentNullException.ThrowIfNull(otherAgentTypes);
        return GenerateCoreAsync(year, quarter, agentType, otherAgentTypes, cancellationToken);
    }

    private async Task<IReadOnlyList<EnasarcoPrincipalStatement>> GenerateCoreAsync(int year, int quarter, string agentType, IReadOnlyList<string> otherAgentTypes, CancellationToken cancellationToken)
    {
        EnasarcoParameter? parameter = null;
        foreach (var type in new[] { agentType }.Concat(otherAgentTypes).Distinct(StringComparer.Ordinal))
        {
            var found = (await parameters.ListAsync(p => p.Year == year && p.AgentType == type, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
                ?? throw EnasarcoErrors.MissingParameters(year, type);
            parameter ??= found;
        }

        var first = new DateOnly(year, ((quarter - 1) * MonthsPerQuarter) + 1, 1);
        var last = first.AddMonths(MonthsPerQuarter).AddDays(-1);
        var inYear = await statements.ListAsync(s => s.Year == year, cancellationToken).ConfigureAwait(false);
        var ofType = inYear.Where(s => string.Equals(s.AgentType, agentType, StringComparison.Ordinal)).ToList();
        var done = ofType.Where(s => s.Quarter == quarter).Select(s => s.ContactId).ToHashSet();
        List<EnasarcoPrincipalStatement> created = [];
        foreach (var agent in await reader.ReadAsync(first, last, cancellationToken).ConfigureAwait(false))
        {
            if (done.Contains(agent.ContactId))
            {
                continue;
            }

            var before = ofType.Where(s => s.Quarter < quarter && s.ContactId == agent.ContactId).Sum(s => s.SubjectBase);
            var statement = new EnasarcoPrincipalStatement(year, quarter, agent.ContactId, agentType);
            statement.Apply(agent.Documents, agent.Commissions, parameter!, EnasarcoContribution.Calculate(agent.Commissions, before, parameter!), before);
            if (statement.PrincipalAmount > 0m)
            {
                statement.AttachJournal(await PostAsync(statement, last, cancellationToken).ConfigureAwait(false));
            }

            await statements.AddAsync(statement, cancellationToken).ConfigureAwait(false);
            created.Add(statement);
        }

        return [.. inYear.Where(s => s.Quarter == quarter), .. created];
    }

    private async Task<Guid> PostAsync(EnasarcoPrincipalStatement statement, DateOnly date, CancellationToken cancellationToken)
    {
        var expense = await postingAccounts.RequireAsync(PostingAccountRoles.PurchaseExpense, cancellationToken).ConfigureAwait(false);
        var payables = await postingAccounts.RequireAsync(PostingAccountRoles.Payables, cancellationToken).ConfigureAwait(false);
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var label = "ENASARCO " + statement.PeriodLabel;
        var period = await periods.ForDateAsync(date, cancellationToken).ConfigureAwait(false);
        var posted = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = date,
                DocumentDate = date,
                Description = label,
                SourceDocumentType = JournalTypes.EnasarcoPrincipalStatementSource,
                SourceDocumentId = statement.Id,
                DocumentNumber = statement.PeriodLabel,
                Lines =
                [
                    new JournalPostingLine { AccountId = expense.Id, DebitAmount = statement.PrincipalAmount, Currency = code, Description = label },
                    new JournalPostingLine { AccountId = payables.Id, CreditAmount = statement.PrincipalAmount, Currency = code, Description = label },
                ],
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
