// <copyright file="SaveAuthorizationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="SaveAuthorizationCommand"/>.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveAuthorizationCommandHandler(
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<Warehouse> warehouses,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveAuthorizationCommand, AuthorizationDto>
{
    /// <inheritdoc/>
    public Task<AuthorizationDto> Handle(SaveAuthorizationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuthorizationDto> HandleCoreAsync(SaveAuthorizationCommand request, CancellationToken cancellationToken)
    {
        var authorization = request.Id is { } id
            ? await authorizations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BondedWarehouseErrors.AuthorizationNotFound()
            : new CustomsWarehouseAuthorization();
        var warehouseId = request.WarehouseId.GetValueOrDefault();
        if (!await warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.UnknownReference("warehouse_id");
        }

        var code = request.AuthorizationCode!.Trim();
        var ownId = authorization.Id;
        if (await authorizations.AnyAsync(a => a.AuthorizationCode == code && a.Id != ownId, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.AuthorizationCodeTaken();
        }

        var ceiling = request.CguMaxCeilingAmount.GetValueOrDefault();
        if (ceiling < authorization.CguUtilizedAmount)
        {
            throw BondedWarehouseErrors.CeilingBelowUtilized(authorization.CguUtilizedAmount);
        }

        authorization.WarehouseId = warehouseId;
        authorization.AuthorizationCode = code;
        authorization.CustomsOfficeCode = request.CustomsOfficeCode!;
        authorization.RegimeType = request.RegimeType!;
        authorization.WarehouseSubtype = request.WarehouseSubtype!;
        authorization.CguGuaranteeReference = request.CguGuaranteeReference;
        authorization.CguMaxCeilingAmount = ceiling;
        authorization.Currency = request.Currency!;
        authorization.AeoCertificateNumber = request.AeoCertificateNumber;
        authorization.AeoStatus = request.AeoStatus!;
        authorization.AeoNextAuditDate = request.AeoNextAuditDate;
        authorization.ValidFrom = request.ValidFrom.GetValueOrDefault();
        authorization.ValidTo = request.ValidTo;
        authorization.IsActive = request.IsActive ?? authorization.IsActive;
        if (request.Id is null)
        {
            await authorizations.AddAsync(authorization, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            authorization.Revision++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AuthorizationDto>(authorization);
    }
}
