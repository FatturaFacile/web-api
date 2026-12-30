// <copyright file="ManualSdsSendCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Handles <see cref="ManualSdsSendCommand"/>: a resend is always allowed, whatever the customer already holds.</summary>
/// <param name="products">The products.</param>
/// <param name="contacts">The customers.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ManualSdsSendCommandHandler(
    IRepository<CatalogProduct> products,
    IRepository<Contact> contacts,
    IRepository<SdsDocumentRevision> revisions,
    SdsDispatcher dispatcher,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ManualSdsSendCommand, SdsDeliveryDto>
{
    /// <inheritdoc/>
    public Task<SdsDeliveryDto> Handle(ManualSdsSendCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdsDeliveryDto> HandleCoreAsync(ManualSdsSendCommand request, CancellationToken cancellationToken)
    {
        var customer = await contacts.GetByIdAsync(request.CustomerId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("customer_id", "The selected customer id is invalid.");
        var productId = request.ProductId!.Value;
        if (!await products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("product_id", "The selected product id is invalid.");
        }

        var revision = await ChooseAsync(request, customer, productId, cancellationToken).ConfigureAwait(false)
            ?? throw DangerousGoodsErrors.Rule("dg_sds_no_active_revision");

        var delivery = await dispatcher.QueueAsync(customer, revision, "manual_resend", source: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SdsDeliveryDto>(delivery) with { RevisionVersion = revision.VersionNumber };
    }

    private async Task<SdsDocumentRevision?> ChooseAsync(ManualSdsSendCommand request, Contact customer, Guid productId, CancellationToken cancellationToken)
    {
        if (request.RevisionId is not { } revisionId)
        {
            return await dispatcher.ResolveAsync(customer, productId, request.Language, cancellationToken).ConfigureAwait(false);
        }

        var found = await revisions.GetByIdAsync(revisionId, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("revision_id", "The selected revision id is invalid.");
        return found.ProductId == productId ? found : null;
    }
}
