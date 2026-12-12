// <copyright file="CreatePaymentProposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Handles <see cref="CreatePaymentProposalCommand"/> (Laravel "PaymentProposalService::propose").
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="proposals">The payment proposals.</param>
/// <param name="proposalLines">The invoices of the proposals.</param>
/// <param name="planner">The planner.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePaymentProposalCommandHandler(
    IRepository<BankAccount> bankAccounts,
    IRepository<PaymentProposal> proposals,
    IRepository<PaymentProposalLine> proposalLines,
    PaymentProposalPlanner planner,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePaymentProposalCommand, PaymentProposalResult>
{
    /// <inheritdoc/>
    public Task<PaymentProposalResult> Handle(CreatePaymentProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentProposalResult> HandleCoreAsync(CreatePaymentProposalCommand command, CancellationToken cancellationToken)
    {
        var accountId = command.BankAccountId.Value!.Value;
        var account = (await bankAccounts.ListAsync(a => a.Id == accountId && a.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw TreasuryErrors.BankAccountNotFound();
        var execution = command.ExecutionDate.Value!.Value;
        var dueUntil = command.DueUntil.Value!.Value;
        var withDiscounts = command.IncludeDiscounts.Value ?? true;
        var supplierIds = command.SupplierIds.Value?.Select(Guid.Parse).ToList();
        var plan = await planner.PlanAsync(account.Currency, execution, dueUntil, withDiscounts, supplierIds, cancellationToken).ConfigureAwait(false);
        if (plan.Lines.Count == 0)
        {
            throw TreasuryErrors.ProposalEmpty();
        }

        var number = "PP-" + execution.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var proposal = new PaymentProposal(
            number,
            account.Id,
            command.Format.Value!,
            execution,
            dueUntil,
            withDiscounts,
            account.Currency,
            plan.Lines.Sum(l => l.Amount),
            plan.Lines.Sum(l => l.DiscountAmount),
            plan.Lines.Count);
        proposal.EnsureIdentity();
        await proposals.AddAsync(proposal, cancellationToken).ConfigureAwait(false);
        var lines = new List<PaymentProposalLine>(plan.Lines.Count);
        foreach (var planned in plan.Lines)
        {
            var line = new PaymentProposalLine(proposal.Id, planned.InvoiceId, planned.SupplierId, planned.Reason, planned.DueDate, planned.DiscountDeadline, planned.OpenAmount, planned.DiscountAmount, planned.Amount);
            lines.Add(line);
            await proposalLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PaymentProposalResult(PaymentProposalPresenter.Present(proposal, lines), plan.Excluded);
    }
}
