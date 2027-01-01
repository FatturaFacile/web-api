// <copyright file="DeleteCrmTerritoryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Handles <see cref="DeleteCrmTerritoryCommand"/>.</summary>
/// <param name="territories">The territories.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmTerritoryCommandHandler(
    IRepository<CrmSalesTerritory> territories,
    IRepository<CrmAccount> accounts,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmTerritoryCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmTerritoryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmTerritoryCommand request, CancellationToken cancellationToken)
    {
        var territory = await territories.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmSalesTerritory), request.Id);
        var id = (Guid?)territory.Id;
        foreach (var account in await accounts.ListAsync(a => a.TerritoryId == id, cancellationToken).ConfigureAwait(false))
        {
            account.TerritoryId = null;
            account.TerritorySource = null;
            account.TerritoryAssignedAt = null;
            accounts.Update(account);
        }

        territories.Remove(territory);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
