// <copyright file="ApprovePaymentProposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Payables;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Handles <see cref="ApprovePaymentProposalCommand"/> (Laravel "PaymentProposalService::approve"): a draft proposal is approved by
/// someone other than its author, every invoice must still be open for the amount proposed, payable, and have an IBAN, and every supplier
/// must pass the compliance gate. The approval turns the proposal into a payment batch, prepared by the author and approved by the
/// approver, ready to be exported; the proposal is marked converted and linked to the batch.
/// </summary>
/// <param name="proposals">The payment proposals.</param>
/// <param name="proposalLines">The invoices of the proposals.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="contacts">The suppliers.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="gate">The compliance gate of the payments.</param>
/// <param name="factory">The payment batch factory.</param>
/// <param name="approval">The approval flow of the payment batches.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="client">The client of the request.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApprovePaymentProposalCommandHandler(
    IRepository<PaymentProposal> proposals,
    IRepository<PaymentProposalLine> proposalLines,
    IRepository<PassiveInvoice> invoices,
    IRepository<Contact> contacts,
    IRepository<BankAccount> bankAccounts,
    ISupplierComplianceGate gate,
    PaymentBatchFactory factory,
    PaymentBatchApprover approval,
    ICurrentUserService currentUser,
    IClientInfo client,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApprovePaymentProposalCommand, PaymentProposalDto>
{
    /// <inheritdoc/>
    public Task<PaymentProposalDto> Handle(ApprovePaymentProposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentProposalDto> HandleCoreAsync(ApprovePaymentProposalCommand command, CancellationToken cancellationToken)
    {
        var approver = currentUser.UserId ?? throw new ForbiddenAccessException();
        var proposal = await proposals.GetByIdAsync(command.PaymentProposalId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentProposalNotFound();
        if (!proposal.IsDraft)
        {
            throw TreasuryErrors.ProposalNotDraft(proposal.ProposalNumber, proposal.Status);
        }

        if (proposal.CreatedBy == approver)
        {
            throw TreasuryErrors.ProposalSelfApproval();
        }

        var proposalId = proposal.Id;
        var lines = await proposalLines.ListAsync(l => l.PaymentProposalId == proposalId, cancellationToken).ConfigureAwait(false);
        var invoiceKeys = lines.Select(l => l.PassiveInvoiceId).ToList();
        var stored = (await invoices.ListAsync(i => invoiceKeys.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var supplierKeys = stored.Values.Select(i => i.SupplierId).Distinct().ToList();
        var suppliers = (await contacts.ListAsync(c => supplierKeys.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        foreach (var supplierId in supplierKeys)
        {
            await gate.AssertCanBePaidAsync(supplierId, cancellationToken).ConfigureAwait(false);
        }

        var payments = new List<PaymentLineDraft>(lines.Count);
        foreach (var line in lines)
        {
            if (!stored.TryGetValue(line.PassiveInvoiceId, out var invoice)
                || invoice.IsPaymentBlocked
                || invoice.OpenAmount != line.OpenAmount
                || PaymentProposalPlanner.IbanOf(invoice, suppliers.GetValueOrDefault(invoice.SupplierId)) is not { } iban)
            {
                throw TreasuryErrors.ProposalChanged();
            }

            payments.Add(new PaymentLineDraft(
                "supplier",
                invoice.SupplierId,
                suppliers[invoice.SupplierId].DisplayName,
                iban,
                RecipientBic: null,
                line.Amount,
                Currency: null,
                "Invoice " + invoice.InvoiceNumber,
                PaymentProposalPlanner.StructuredReferenceOf(invoice),
                invoice.Id));
        }

        var batch = await CreateBatchAsync(proposal, payments, approver, cancellationToken).ConfigureAwait(false);
        proposal.Approve(approver, clock.UtcNow, batch.Id);
        proposals.Update(proposal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PaymentProposalPresenter.Present(proposal, lines);
    }

    private async Task<PaymentBatch> CreateBatchAsync(PaymentProposal proposal, IReadOnlyList<PaymentLineDraft> payments, Guid approver, CancellationToken cancellationToken)
    {
        var account = await bankAccounts.GetByIdAsync(proposal.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var method = string.Equals(proposal.Format, PaymentProposalFormats.IsoPain001Ch, StringComparison.Ordinal) ? PaymentBatchMethods.SwissQrPain001 : PaymentBatchMethods.SepaCreditTransfer;
        var draft = new PaymentBatchDraft(account, proposal.ProposalNumber, method, proposal.Format, proposal.ExecutionDate, proposal.Currency, proposal.CreatedBy);
        var created = await factory.CreateAsync(draft, payments, cancellationToken).ConfigureAwait(false);
        PaymentBatchApprover.Submit(created.Batch);
        await approval.ApproveAsync(created.Batch, approver, client.IpAddress, cancellationToken).ConfigureAwait(false);
        return created.Batch;
    }
}
