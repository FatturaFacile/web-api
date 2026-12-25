// <copyright file="CancelIntercompanyTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="CancelIntercompanyTransactionCommand"/>; the user needs the permission on both companies.</summary>
/// <param name="access">The access rules.</param>
/// <param name="transactions">The operations.</param>
/// <param name="documents">The documents.</param>
/// <param name="ledger">The postings.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelIntercompanyTransactionCommandHandler(
    CorporateAccess access,
    IRepository<CorporateIntercompanyTransaction> transactions,
    IRepository<CorporateIntercompanyDocument> documents,
    CorporateIntercompanyLedger ledger,
    IntercompanyPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelIntercompanyTransactionCommand, IntercompanyTransactionDetailDto>
{
    /// <inheritdoc/>
    public Task<IntercompanyTransactionDetailDto> Handle(CancelIntercompanyTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyTransactionDetailDto> HandleCoreAsync(CancelIntercompanyTransactionCommand request, CancellationToken cancellationToken)
    {
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.IntercompanyManage, companyId: null);
        var transaction = await transactions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw CorporateGroupErrors.TransactionNotFound();
        actor.Require(CompanyPermissions.IntercompanyManage, transaction.SellerCompanyId);
        actor.Require(CompanyPermissions.IntercompanyManage, transaction.BuyerCompanyId);
        if (string.Equals(transaction.Status, CorporateIntercompanyVocabulary.StatusCancelled, StringComparison.Ordinal))
        {
            throw CorporateGroupErrors.AlreadyCancelled();
        }

        var date = request.ReversalDate ?? ledger.Today;
        var reason = string.IsNullOrWhiteSpace(request.Reason) ? "Intercompany transaction " + transaction.Reference + " cancelled" : request.Reason;
        (Guid Company, Guid? Entry)[] sides = [(transaction.SellerCompanyId, transaction.SellerJournalEntryId), (transaction.BuyerCompanyId, transaction.BuyerJournalEntryId)];
        foreach (var (company, entry) in sides)
        {
            if (entry is { } id)
            {
                _ = await ledger.ReverseAsync(company, id, date, reason, cancellationToken).ConfigureAwait(false);
            }
        }

        var stored = await documents.ListAsync(d => d.TransactionId == transaction.Id, cancellationToken).ConfigureAwait(false);
        var voided = new List<CorporateIntercompanyDocument>();
        foreach (var row in stored)
        {
            var document = await documents.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) ?? row;
            document.Status = CorporateIntercompanyVocabulary.StatusCancelled;
            documents.Update(document);
            voided.Add(document);
        }

        transaction.Status = CorporateIntercompanyVocabulary.StatusCancelled;
        transaction.CancelledOn = date;
        transactions.Update(transaction);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(transaction, voided, cancellationToken).ConfigureAwait(false);
    }
}
