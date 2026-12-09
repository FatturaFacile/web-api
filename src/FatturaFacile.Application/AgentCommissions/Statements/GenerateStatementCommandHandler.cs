// <copyright file="GenerateStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="GenerateStatementCommand"/> (Laravel "StatementService::generate"): the statement, its lines and the numbers
/// of the entries it settles are saved together with the new yearly balance of the agent, or not at all.
/// </summary>
/// <param name="reader">The statement reader.</param>
/// <param name="computer">The statement computer.</param>
/// <param name="numbering">The statement numbering.</param>
/// <param name="statements">The statements.</param>
/// <param name="lines">The statement lines.</param>
/// <param name="entries">The ledger entries.</param>
/// <param name="balances">The yearly balances.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateStatementCommandHandler(
    StatementReader reader,
    StatementComputer computer,
    StatementNumbering numbering,
    IRepository<Statement> statements,
    IRepository<StatementLine> lines,
    IRepository<CommissionEntry> entries,
    IRepository<AgentYearBalance> balances,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateStatementCommand, StatementDto>
{
    /// <inheritdoc/>
    public Task<StatementDto> Handle(GenerateStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementDto> HandleCoreAsync(GenerateStatementCommand command, CancellationToken cancellationToken)
    {
        var profile = await reader.RequireAgentAsync(command.AgentProfileId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var start = command.PeriodStart.Value!.Value;
        var end = command.PeriodEnd.Value!.Value;
        var existing = (await balances.ListAsync(b => b.AgentProfileId == profile.Id && b.Year == end.Year, cancellationToken).ConfigureAwait(false)).SingleOrDefault();
        var balance = existing ?? new AgentYearBalance(profile.Id, end.Year);
        var computed = await computer.ComputeAsync(profile, start, end, balance, cancellationToken).ConfigureAwait(false);
        if (computed.Lines.Count == 0)
        {
            throw StatementErrors.Nothing();
        }

        var summary = computed.Summary;
        var fiscal = summary.Fiscal;
        var snapshot = new StatementSnapshot
        {
            Fiscal = FiscalFiguresDto.From(fiscal),
            BalanceBefore = YearBalanceSnapshot.From(balance),
            Actor = currentUser.UserId,
        };
        var statement = new Statement(
            profile.Id,
            await numbering.NextStatementAsync(end.Year, cancellationToken).ConfigureAwait(false),
            command.PeriodType.Or(fallback: null) ?? PeriodTypes.Custom,
            start,
            end,
            summary.Currency)
        {
            BaseTotal = summary.BaseTotal,
            OwnCommissionTotal = summary.OwnCommissionTotal,
            OverrideCommissionTotal = summary.OverrideCommissionTotal,
            ClawbackTotal = summary.ClawbackTotal,
            GrossCommission = summary.GrossCommission,
            EnasarcoBase = fiscal.EnasarcoBase,
            EnasarcoAgent = fiscal.EnasarcoAgent,
            EnasarcoCompany = fiscal.EnasarcoCompany,
            FirrAccrual = fiscal.Firr,
            WithholdingBase = fiscal.WithholdingBase,
            WithholdingAmount = fiscal.Withholding,
            VatAmount = fiscal.Vat,
            NetPayable = summary.NetPayable,
            BlockedAmount = summary.BlockedAmount,
            MassimaleReached = fiscal.MassimaleReached,
            FiscalSnapshot = snapshot.ToJson(),
        };
        statement.EnsureIdentity();
        await statements.AddAsync(statement, cancellationToken).ConfigureAwait(false);
        foreach (var draft in computed.Lines)
        {
            var line = new StatementLine(statement.Id, draft.EntryId, draft.InvoiceId, draft.Role, draft.AccrualBasis, draft.CommissionAmount);
            line.SetInvoice(draft.InvoiceNumber, draft.InvoiceDate, draft.CustomerName);
            line.SetAmounts(draft.BaseAmount, draft.Rate);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            var entry = await entries.GetByIdAsync(draft.EntryId, cancellationToken).ConfigureAwait(false);
            if (entry is not null)
            {
                entry.AddStatementPayment(draft.CommissionAmount);
                entries.Update(entry);
            }
        }

        balance.CommissionYtd = fiscal.CommissionYtdAfter;
        balance.EnasarcoBaseYtd = fiscal.EnasarcoBaseYtdAfter;
        balance.EnasarcoAgentYtd = fiscal.EnasarcoAgentYtdAfter;
        balance.EnasarcoCompanyYtd = fiscal.EnasarcoCompanyYtdAfter;
        balance.FirrYtd = fiscal.FirrYtdAfter;
        balance.Massimale = fiscal.Massimale;
        balance.Minimale = fiscal.Minimale;
        if (existing is null)
        {
            await balances.AddAsync(balance, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            balances.Update(balance);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(statement, cancellationToken).ConfigureAwait(false);
    }
}
