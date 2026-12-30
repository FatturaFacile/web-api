// <copyright file="IntercompanyPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Builds the detail of an intercompany operation.</summary>
/// <param name="companies">The companies.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IntercompanyPresenter(IRepository<Company> companies, IMapper mapper)
{
    private static readonly string[] DocumentOrder =
    [
        CorporateIntercompanyVocabulary.SalesOrder, CorporateIntercompanyVocabulary.SalesInvoice,
        CorporateIntercompanyVocabulary.PurchaseOrder, CorporateIntercompanyVocabulary.PurchaseInvoice,
    ];

    /// <summary>Builds the detail.</summary>
    /// <param name="transaction">The operation.</param>
    /// <param name="documents">The documents to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detail; a deleted company is <see langword="null"/>.</returns>
    public Task<IntercompanyTransactionDetailDto> PresentAsync(
        CorporateIntercompanyTransaction transaction,
        IEnumerable<CorporateIntercompanyDocument> documents,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(documents);
        return PresentCoreAsync(transaction, documents, cancellationToken);
    }

    private async Task<IntercompanyTransactionDetailDto> PresentCoreAsync(
        CorporateIntercompanyTransaction transaction,
        IEnumerable<CorporateIntercompanyDocument> documents,
        CancellationToken cancellationToken)
    {
        var seller = await companies.GetByIdAsync(transaction.SellerCompanyId, cancellationToken).ConfigureAwait(false);
        var buyer = await companies.GetByIdAsync(transaction.BuyerCompanyId, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntercompanyTransactionDetailDto>(transaction) with
        {
            Seller = seller is null ? null : mapper.Map<IntercompanyCompanyDto>(seller),
            Buyer = buyer is null ? null : mapper.Map<IntercompanyCompanyDto>(buyer),
            Documents = mapper.Map<IReadOnlyList<IntercompanyDocumentDto>>(documents.OrderBy(d => Array.IndexOf(DocumentOrder, d.DocumentType)).ToList()),
        };
    }
}
