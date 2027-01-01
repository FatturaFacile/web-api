// <copyright file="SaveCrmTerritoryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Handles <see cref="SaveCrmTerritoryCommand"/>.</summary>
/// <param name="territories">The territories.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmTerritoryCommandHandler(IRepository<CrmSalesTerritory> territories, CrmReferences references, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmTerritoryCommand, CrmTerritoryDto>
{
    /// <inheritdoc/>
    public Task<CrmTerritoryDto> Handle(SaveCrmTerritoryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmTerritoryDto> HandleCoreAsync(SaveCrmTerritoryCommand request, CancellationToken cancellationToken)
    {
        var territory = request.Id is { } id
            ? await territories.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmSalesTerritory), id)
            : new CrmSalesTerritory();

        if (request.Code is { } code && !string.Equals(code, territory.Code, StringComparison.Ordinal))
        {
            if (await territories.AnyAsync(t => t.Code == code, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_code_taken", "code", "The code is already in use.");
            }

            territory.Code = code;
        }

        await references.EnsureMemberAsync(request.OwnerUserId.Value, "owner_user_id", cancellationToken).ConfigureAwait(false);
        territory.Name = request.Name ?? territory.Name;
        territory.OwnerUserId = request.OwnerUserId.HasValue ? request.OwnerUserId.Value : territory.OwnerUserId;
        territory.Criteria = request.Criteria.HasValue ? CrmTerritoryRules.Write(request.Criteria.Value) : territory.Criteria;
        territory.Priority = request.Priority ?? territory.Priority;
        territory.IsActive = request.IsActive ?? territory.IsActive;
        if (request.Id is null)
        {
            await territories.AddAsync(territory, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            territories.Update(territory);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmTerritoryDto.From(territory);
    }
}
