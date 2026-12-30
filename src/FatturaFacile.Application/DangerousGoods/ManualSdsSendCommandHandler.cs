// <copyright file="ManualSdsSendCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Sends a sheet.</summary>
/// <param name="products">The products dependency.</param>
/// <param name="contacts">The contacts dependency.</param>
/// <param name="revisions">The revisions dependency.</param>
/// <param name="dispatcher">The dispatcher dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class ManualSdsSendCommandHandler(
    DangerousProducts products,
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
        var customer = await contacts.GetByIdAsync(request.CustomerId!.Value, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_customer_not_found");
        var product = await products.FindAsync(request.ProductId!.Value, cancellationToken).ConfigureAwait(false);
        var revision = await ChooseAsync(request, customer, product.Id, cancellationToken).ConfigureAwait(false)
            ?? throw DangerousGoodsErrors.Rule("dg_sds_no_active_revision");

        var delivery = await dispatcher.DeliverAsync(customer, revision, "manual_resend", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SdsDeliveryDto>(delivery) with { RevisionVersion = revision.VersionNumber };
    }

    private async Task<SdsDocumentRevision?> ChooseAsync(ManualSdsSendCommand request, Contact customer, Guid productId, CancellationToken cancellationToken)
    {
        if (request.RevisionId is not { } revisionId)
        {
            return await dispatcher.ResolveAsync(customer, productId, request.Language, cancellationToken).ConfigureAwait(false);
        }

        var found = await revisions.GetByIdAsync(revisionId, cancellationToken).ConfigureAwait(false);
        return found?.ProductId == productId ? found : null;
    }
}
