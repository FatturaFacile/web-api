// <copyright file="DeleteBranchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="DeleteBranchCommand"/>.</summary>
/// <param name="records">The branches the user may work on.</param>
/// <param name="branches">The branches.</param>
/// <param name="purchaseOrders">The purchase orders.</param>
/// <param name="vatEntries">The VAT register entries.</param>
/// <param name="sequences">The sectional sequences.</param>
/// <param name="transfers">The internal transfers.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="journalEntries">The journal entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBranchCommandHandler(
    BranchRecords records,
    IRepository<Branch> branches,
    IRepository<PurchaseOrder> purchaseOrders,
    IRepository<ItalianVatRegisterEntry> vatEntries,
    IRepository<SectionalDocumentSequence> sequences,
    IRepository<Art36InternalTransfer> transfers,
    IRepository<Invoice> invoices,
    IRepository<JournalEntry> journalEntries,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBranchCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBranchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteBranchCommand request, CancellationToken cancellationToken)
    {
        var branch = await records.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = branch.Id;
        if (await HasDocumentsAsync(id, cancellationToken).ConfigureAwait(false))
        {
            throw MultiBranchErrors.BranchHasDocuments();
        }

        // The sequences that never issued a number go with the branch.
        foreach (var sequence in await sequences.ListAsync(s => s.BranchId == id, cancellationToken).ConfigureAwait(false))
        {
            sequences.Remove(sequence);
        }

        branches.Remove(branch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<bool> HasDocumentsAsync(Guid id, CancellationToken cancellationToken) =>
        await HasTradeDocumentsAsync(id, cancellationToken).ConfigureAwait(false)
        || await HasNumberedDocumentsAsync(id, cancellationToken).ConfigureAwait(false);

    private async Task<bool> HasTradeDocumentsAsync(Guid id, CancellationToken cancellationToken) =>
        await purchaseOrders.AnyAsync(o => o.BranchId == id, cancellationToken).ConfigureAwait(false)
        || await invoices.AnyAsync(i => i.BranchId == id, cancellationToken).ConfigureAwait(false)
        || await journalEntries.AnyAsync(e => e.BranchId == id, cancellationToken).ConfigureAwait(false);

    private async Task<bool> HasNumberedDocumentsAsync(Guid id, CancellationToken cancellationToken) =>
        await vatEntries.AnyAsync(e => e.BranchId == id, cancellationToken).ConfigureAwait(false)
        || await sequences.AnyAsync(s => s.BranchId == id && s.CurrentLastNumber > 0, cancellationToken).ConfigureAwait(false)
        || await transfers.AnyAsync(t => t.BranchId == id, cancellationToken).ConfigureAwait(false);
}
