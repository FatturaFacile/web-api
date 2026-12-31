// <copyright file="AddCustomsDossierDeliveryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="AddCustomsDossierDeliveryCommand"/>.</summary>
/// <param name="store">The dossiers.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="notes">The delivery notes.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddCustomsDossierDeliveryCommandHandler(CustomsDossierStore store, IRepository<CustomsDossierDelivery> deliveries, IRepository<DeliveryNote> notes, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<AddCustomsDossierDeliveryCommand, CustomsDossierDeliveryDto>
{
    /// <inheritdoc/>
    public Task<CustomsDossierDeliveryDto> Handle(AddCustomsDossierDeliveryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDossierDeliveryDto> HandleCoreAsync(AddCustomsDossierDeliveryCommand request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.DeliveryNoteId.Value is { } note && !await notes.AnyAsync(n => n.Id == note, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("delivery_note_id");
        }

        var id = dossier.Id;
        var packages = request.Packages.Value!.Value;
        var delivered = (await deliveries.ListAsync(d => d.DossierId == id, cancellationToken).ConfigureAwait(false)).Sum(d => d.Packages);
        if (dossier.Packages > 0 && (long)delivered + packages > dossier.Packages)
        {
            throw CustomsErrors.DeliveriesExceedPackages();
        }

        var delivery = new CustomsDossierDelivery
        {
            DossierId = id,
            DeliveryNoteId = request.DeliveryNoteId.Value,
            Packages = packages,
            GrossWeightKg = request.GrossWeightKg.Value ?? 0m,
            DeliveredOn = request.DeliveredOn.Value,
            Recipient = request.Recipient.Value,
        };
        await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        if (dossier.Packages > 0 && delivered + packages == dossier.Packages)
        {
            dossier.Status = CustomsDossierStatuses.Delivered;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomsDossierDeliveryDto>(delivery);
    }
}
