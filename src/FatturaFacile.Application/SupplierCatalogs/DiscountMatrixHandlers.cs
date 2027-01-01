// <copyright file="DiscountMatrixHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The discount rules; a change reprices the articles of the supplier.</summary>
/// <param name="matrices">The rules.</param>
/// <param name="importer">Reprices the articles.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="paging">Paging.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DiscountMatrixHandlers(
    IRepository<SupplierDiscountMatrix> matrices,
    CatalogImporter importer,
    CatalogSuppliers suppliers,
    CatalogPaging paging,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListDiscountMatricesQuery, GridPagedResult<DiscountMatrixDto>>,
    IRequestHandler<GetDiscountMatrixQuery, DiscountMatrixDto>,
    IRequestHandler<SaveDiscountMatrixCommand, DiscountMatrixDto>,
    IRequestHandler<DeleteDiscountMatrixCommand, bool>
{
    /// <inheritdoc/>
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    public Task<GridPagedResult<DiscountMatrixDto>> Handle(ListDiscountMatricesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = matrices.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(m => m.SupplierId == supplierId);
        }

        if (!string.IsNullOrEmpty(request.RuleType))
        {
            query = query.Where(m => m.RuleType == request.RuleType);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(m => m.Code.ToLower().Contains(term) || (m.Description != null && m.Description.ToLower().Contains(term)));
        }

        return paging.PageAsync<SupplierDiscountMatrix, DiscountMatrixDto>(
            query.OrderBy(m => m.Code).ThenBy(m => m.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<DiscountMatrixDto>>([.. rows.Select(Map)]),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DiscountMatrixDto> Handle(GetDiscountMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DiscountMatrixDto> Handle(SaveDiscountMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDiscountMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DeleteAsync(request.Id, cancellationToken);
    }

    private static DiscountMatrixDto Map(SupplierDiscountMatrix m) => new(
        m.Id,
        m.SupplierId,
        m.RuleType,
        m.Code,
        m.Description,
        m.Discount1,
        m.Discount2,
        m.Discount3,
        m.NetOverridePrice,
        m.MultiplierOverride,
        m.ValidFrom,
        m.ValidUntil,
        m.Source,
        m.IsActive,
        m.CreatedAt);

    private async Task<SupplierDiscountMatrix> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await matrices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("rule");

    private async Task<DiscountMatrixDto> GetAsync(Guid id, CancellationToken cancellationToken) =>
        Map(await RequireAsync(id, cancellationToken).ConfigureAwait(false));

    private async Task<DiscountMatrixDto> SaveAsync(SaveDiscountMatrixCommand command, CancellationToken cancellationToken)
    {
        var input = command.Input;
        SupplierDiscountMatrix rule;
        if (command.Id is { } id)
        {
            rule = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
            matrices.Update(rule);
        }
        else
        {
            var supplier = await suppliers.RequireAsync(input.SupplierId, cancellationToken).ConfigureAwait(false);
            rule = new SupplierDiscountMatrix { SupplierId = supplier.Id };
            await matrices.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }

        rule.RuleType = input.RuleType ?? rule.RuleType;
        rule.Code = input.Code?.Trim() ?? rule.Code;
        rule.Description = input.Description;
        rule.Discount1 = input.Discount1 ?? 0m;
        rule.Discount2 = input.Discount2 ?? 0m;
        rule.Discount3 = input.Discount3 ?? 0m;
        rule.NetOverridePrice = input.NetOverridePrice;
        rule.MultiplierOverride = input.MultiplierOverride;
        rule.ValidFrom = input.ValidFrom;
        rule.ValidUntil = input.ValidUntil;
        rule.IsActive = input.IsActive ?? rule.IsActive;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await importer.RepriceAsync(rule.SupplierId, cancellationToken).ConfigureAwait(false);
        return Map(rule);
    }

    private async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        matrices.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await importer.RepriceAsync(rule.SupplierId, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
