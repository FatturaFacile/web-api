// <copyright file="RefreshCaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Handles <see cref="RefreshCaseCommand"/> (Laravel "CollectionCaseService::refresh").</summary>
/// <param name="cases">The cases.</param>
/// <param name="engine">The case engine.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class RefreshCaseCommandHandler(IRepository<CreditCollectionCase> cases, CollectionCaseEngine engine, CollectionCasePresenter presenter)
    : IRequestHandler<RefreshCaseCommand, CollectionCaseDto>
{
    /// <inheritdoc/>
    public Task<CollectionCaseDto> Handle(RefreshCaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollectionCaseDto> HandleCoreAsync(RefreshCaseCommand command, CancellationToken cancellationToken)
    {
        var found = await cases.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseNotFound();
        _ = await engine.RefreshAsync(found, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
