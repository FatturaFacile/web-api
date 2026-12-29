// <copyright file="VatExtractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="VatExtractionCommand"/>.
/// </summary>
/// <param name="register">The register.</param>
/// <param name="entries">The rows.</param>
/// <param name="authorizations">The authorizations.</param>
/// <param name="products">The products.</param>
/// <param name="selfInvoices">The self-invoice issuer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VatExtractionCommandHandler(
    VatDepotRegister register,
    IRepository<VatDepotRegisterEntry> entries,
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<CatalogProduct> products,
    VatSelfInvoiceIssuer selfInvoices,
    IMapper mapper,
    IPublisher publisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VatExtractionCommand, VatExtractionResultDto>
{
    private const decimal DefaultVatRatePercent = 22m;

    /// <inheritdoc/>
    public Task<VatExtractionResultDto> Handle(VatExtractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatExtractionResultDto> HandleCoreAsync(VatExtractionCommand request, CancellationToken cancellationToken)
    {
        var productId = request.ProductId.GetValueOrDefault();
        if (!await products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.UnknownReference("product_id");
        }

        var rate = string.Equals(request.MovementType, BondedWarehouseVocabulary.ExtractionLetterOfIntent, StringComparison.Ordinal)
            ? 0m
            : request.VatRatePercent ?? DefaultVatRatePercent;
        var (taxableBase, vatAmount, total) = VatDepotCalculator.Extraction(request.BaseGoodsValue.GetValueOrDefault(), request.StorageAndProcessingServicesValue ?? 0m, rate);
        var authorizationId = request.AuthorizationId.GetValueOrDefault();
        var quantity = request.Quantity.GetValueOrDefault();
        var documentType = VatDepotCalculator.DocumentTypeOf(request.MovementType!);
        if (request.Preview)
        {
            if (!await authorizations.AnyAsync(a => a.Id == authorizationId, cancellationToken).ConfigureAwait(false))
            {
                throw BondedWarehouseErrors.UnknownReference("authorization_id");
            }

            var available = await register.BalanceAsync(authorizationId, productId, request.LotReference, cancellationToken).ConfigureAwait(false);
            var preview = new VatExtractionPreviewDto(
                taxableBase,
                rate,
                vatAmount,
                total,
                documentType,
                available,
                available >= quantity,
                string.Equals(request.MovementType, BondedWarehouseVocabulary.ExtractionTd23, StringComparison.Ordinal));
            return new VatExtractionResultDto(preview, Entry: null);
        }

        var date = request.MovementDate.GetValueOrDefault();
        var authorization = await register.OpenAsync(authorizationId, date, cancellationToken).ConfigureAwait(false);
        var balance = await register.BalanceAsync(authorization.Id, productId, request.LotReference, cancellationToken).ConfigureAwait(false);
        if (balance < quantity)
        {
            throw BondedWarehouseErrors.InsufficientDepotStock(balance, quantity);
        }

        var invoice = await selfInvoices.IssueAsync(request, rate, taxableBase, cancellationToken).ConfigureAwait(false);
        var entry = new VatDepotRegisterEntry
        {
            AuthorizationId = authorization.Id,
            RegisterProgressiveNumber = await register.NextProgressiveAsync(authorization.Id, cancellationToken).ConfigureAwait(false),
            MovementType = request.MovementType!,
            MovementDate = date,
            ProductId = productId,
            LotReference = request.LotReference,
            Quantity = quantity,
            BaseGoodsValue = request.BaseGoodsValue.GetValueOrDefault(),
            StorageAndProcessingServicesValue = request.StorageAndProcessingServicesValue ?? 0m,
            TotalTaxableExtractionBase = taxableBase,
            VatRatePercent = rate,
            VatAmount = vatAmount,
            SelfInvoiceId = invoice.Id,
            SdiDocumentType = documentType,
            F24PaymentReference = request.F24PaymentReference,
            F24PaymentDate = request.F24PaymentDate,
            Notes = request.Notes,
        };
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await publisher.Publish(
            new VatDepotExtractionEmittedNotification(entry.Id, authorization.Id, invoice.Id, documentType, vatAmount),
            cancellationToken).ConfigureAwait(false);
        return new VatExtractionResultDto(Preview: null, mapper.Map<VatRegisterDto>(entry));
    }
}
