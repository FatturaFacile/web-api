// <copyright file="OriginStatusHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The origins declared by the suppliers.</summary>
/// <param name="statuses">The declared origins.</param>
/// <param name="items">The articles.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="paging">Paging.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OriginStatusHandlers(
    IRepository<SupplierOriginStatus> statuses,
    IRepository<ExternalCatalogItem> items,
    CatalogSuppliers suppliers,
    CatalogPaging paging,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListOriginStatusesQuery, GridPagedResult<OriginStatusDto>>,
    IRequestHandler<GetOriginStatusQuery, OriginStatusDto>,
    IRequestHandler<SaveOriginStatusCommand, OriginStatusDto>,
    IRequestHandler<DeleteOriginStatusCommand, bool>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<OriginStatusDto>> Handle(ListOriginStatusesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = statuses.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(s => s.SupplierId == supplierId);
        }

        if (request.ItemId is { } itemId)
        {
            query = query.Where(s => s.ItemId == itemId);
        }

        if (!string.IsNullOrEmpty(request.PreferentialStatus))
        {
            query = query.Where(s => s.PreferentialStatus == request.PreferentialStatus);
        }

        if (!string.IsNullOrEmpty(request.OriginCountry))
        {
            var country = request.OriginCountry.ToUpperInvariant();
            query = query.Where(s => s.OriginCountry == country);
        }

        return paging.PageAsync<SupplierOriginStatus, OriginStatusDto>(
            query.OrderBy(s => s.OriginCountry).ThenBy(s => s.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<OriginStatusDto>>([.. rows.Select(Map)]),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OriginStatusDto> Handle(GetOriginStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OriginStatusDto> Handle(SaveOriginStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOriginStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DeleteAsync(request.Id, cancellationToken);
    }

    private static OriginStatusDto Map(SupplierOriginStatus s) => new(
        s.Id,
        s.SupplierId,
        s.ItemId,
        s.OriginCountry,
        s.PreferentialStatus,
        s.AgreementCode,
        s.HsCode,
        s.DutyRatePercent,
        s.PreferentialDutyRatePercent,
        s.ValidFrom,
        s.ValidUntil,
        s.Notes,
        s.CreatedAt);

    private async Task<SupplierOriginStatus> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await statuses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("origin_status");

    private async Task<OriginStatusDto> GetAsync(Guid id, CancellationToken cancellationToken) =>
        Map(await RequireAsync(id, cancellationToken).ConfigureAwait(false));

    private async Task<OriginStatusDto> SaveAsync(SaveOriginStatusCommand command, CancellationToken cancellationToken)
    {
        var input = command.Input;
        SupplierOriginStatus status;
        if (command.Id is { } id)
        {
            status = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
            statuses.Update(status);
        }
        else
        {
            var supplier = await suppliers.RequireAsync(input.SupplierId, cancellationToken).ConfigureAwait(false);
            if (input.ItemId is { } itemId && !await items.AnyAsync(i => i.Id == itemId && i.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false))
            {
                throw CatalogErrors.Invalid("item_invalid", "item_id", "The selected item id is invalid.");
            }

            status = new SupplierOriginStatus { SupplierId = supplier.Id, ItemId = input.ItemId };
            await statuses.AddAsync(status, cancellationToken).ConfigureAwait(false);
        }

        status.OriginCountry = input.OriginCountry?.ToUpperInvariant() ?? status.OriginCountry;
        status.PreferentialStatus = input.PreferentialStatus ?? status.PreferentialStatus;
        status.AgreementCode = input.AgreementCode;
        status.HsCode = input.HsCode;
        status.DutyRatePercent = input.DutyRatePercent;
        status.PreferentialDutyRatePercent = input.PreferentialDutyRatePercent;
        status.ValidFrom = input.ValidFrom;
        status.ValidUntil = input.ValidUntil;
        status.Notes = input.Notes;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Map(status);
    }

    private async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        statuses.Remove(await RequireAsync(id, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
