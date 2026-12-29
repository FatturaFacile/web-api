// <copyright file="RegisterVatInboundCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="RegisterVatInboundCommand"/>.
/// </summary>
/// <param name="register">The register.</param>
/// <param name="entries">The rows.</param>
/// <param name="products">The products.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterVatInboundCommandHandler(
    VatDepotRegister register,
    IRepository<VatDepotRegisterEntry> entries,
    IRepository<CatalogProduct> products,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterVatInboundCommand, VatRegisterDto>
{
    /// <inheritdoc/>
    public Task<VatRegisterDto> Handle(RegisterVatInboundCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatRegisterDto> HandleCoreAsync(RegisterVatInboundCommand request, CancellationToken cancellationToken)
    {
        var productId = request.ProductId.GetValueOrDefault();
        if (!await products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.UnknownReference("product_id");
        }

        var date = request.MovementDate.GetValueOrDefault();
        var authorization = await register.OpenAsync(request.AuthorizationId.GetValueOrDefault(), date, cancellationToken).ConfigureAwait(false);
        var entry = new VatDepotRegisterEntry
        {
            AuthorizationId = authorization.Id,
            RegisterProgressiveNumber = await register.NextProgressiveAsync(authorization.Id, cancellationToken).ConfigureAwait(false),
            MovementType = request.MovementType!,
            MovementDate = date,
            ProductId = productId,
            LotReference = request.LotReference,
            Quantity = request.Quantity.GetValueOrDefault(),
            BaseGoodsValue = request.BaseGoodsValue.GetValueOrDefault(),
            Notes = request.Notes,
        };
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<VatRegisterDto>(entry);
    }
}
