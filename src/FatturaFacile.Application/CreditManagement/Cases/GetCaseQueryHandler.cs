// <copyright file="GetCaseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Handles <see cref="GetCaseQuery"/>.</summary>
/// <param name="cases">The cases.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class GetCaseQueryHandler(IRepository<CreditCollectionCase> cases, CollectionCasePresenter presenter) : IRequestHandler<GetCaseQuery, CollectionCaseDto>
{
    /// <inheritdoc/>
    public Task<CollectionCaseDto> Handle(GetCaseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollectionCaseDto> HandleCoreAsync(GetCaseQuery request, CancellationToken cancellationToken)
    {
        var found = await cases.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseNotFound();
        return await presenter.DetailAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
