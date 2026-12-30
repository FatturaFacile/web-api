// <copyright file="GetIntercompanyTransactionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>
/// Handles <see cref="GetIntercompanyTransactionQuery"/>: the permission on one side is enough to look, and each company only shows
/// its own documents.
/// </summary>
/// <param name="access">The access rules.</param>
/// <param name="transactions">The operations.</param>
/// <param name="documents">The documents.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetIntercompanyTransactionQueryHandler(
    CorporateAccess access,
    IRepository<CorporateIntercompanyTransaction> transactions,
    IRepository<CorporateIntercompanyDocument> documents,
    IntercompanyPresenter presenter)
    : IRequestHandler<GetIntercompanyTransactionQuery, IntercompanyTransactionDetailDto>
{
    /// <inheritdoc/>
    public Task<IntercompanyTransactionDetailDto> Handle(GetIntercompanyTransactionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyTransactionDetailDto> HandleCoreAsync(GetIntercompanyTransactionQuery request, CancellationToken cancellationToken)
    {
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.IntercompanyView, companyId: null);
        var transaction = await transactions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw CorporateGroupErrors.TransactionNotFound();
        if (!actor.Allows(CompanyPermissions.IntercompanyView, transaction.SellerCompanyId)
            && !actor.Allows(CompanyPermissions.IntercompanyView, transaction.BuyerCompanyId))
        {
            throw CorporateGroupErrors.PermissionDenied(CompanyPermissions.IntercompanyView);
        }

        var rows = await documents.ListAsync(d => d.TransactionId == transaction.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(transaction, rows.Where(d => actor.CanReach(d.CompanyId)), cancellationToken).ConfigureAwait(false);
    }
}
