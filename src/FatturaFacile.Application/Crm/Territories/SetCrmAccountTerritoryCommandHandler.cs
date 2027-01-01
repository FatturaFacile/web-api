// <copyright file="SetCrmAccountTerritoryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Handles <see cref="SetCrmAccountTerritoryCommand"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="territories">The territories.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetCrmAccountTerritoryCommandHandler(
    IRepository<CrmAccount> accounts,
    IRepository<CrmSalesTerritory> territories,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SetCrmAccountTerritoryCommand, CrmTerritoryAccountDto>
{
    /// <inheritdoc/>
    public Task<CrmTerritoryAccountDto> Handle(SetCrmAccountTerritoryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmTerritoryAccountDto> HandleCoreAsync(SetCrmAccountTerritoryCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAccount), request.Id);
        CrmSalesTerritory? territory = null;
        if (request.TerritoryId is { } id)
        {
            territory = await territories.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CrmReferences.Unknown("territory_id");
        }

        account.TerritoryId = territory?.Id;
        account.TerritorySource = territory is null ? null : "manual";
        account.TerritoryAssignedAt = territory is null ? null : clock.UtcNow;
        account.OwnerUserId ??= territory?.OwnerUserId;
        accounts.Update(account);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmTerritoryAccountDto.From(account);
    }
}
