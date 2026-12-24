// <copyright file="SaveCustomsDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="SaveCustomsDossierCommand"/>.</summary>
/// <param name="store">The dossiers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="opener">The numbering of new dossiers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCustomsDossierCommandHandler(CustomsDossierStore store, IRepository<Contact> contacts, CustomsDossierOpener opener, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCustomsDossierCommand, CustomsDossierDto>
{
    /// <inheritdoc/>
    public Task<CustomsDossierDto> Handle(SaveCustomsDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CustomsDossier target, SaveCustomsDossierCommand request)
    {
        target.CustomerContactId = request.CustomerContactId.Or(target.CustomerContactId) ?? target.CustomerContactId;
        target.ServiceType = request.ServiceType.Or(target.ServiceType)!;
        target.Direction = request.Direction.Or(target.Direction)!;
        target.Currency = request.Currency.Or(target.Currency)!;
        target.Status = request.Status.Or(target.Status)!;
        target.OriginCountry = request.OriginCountry.Or(target.OriginCountry);
        target.DestinationCountry = request.DestinationCountry.Or(target.DestinationCountry);
        target.Incoterms = request.Incoterms.Or(target.Incoterms);
        target.GrossWeightKg = request.GrossWeightKg.Or(target.GrossWeightKg) ?? 0m;
        target.VolumeM3 = request.VolumeM3.Or(target.VolumeM3) ?? 0m;
        target.Packages = request.Packages.Or(target.Packages) ?? 0;
        target.Notes = request.Notes.Or(target.Notes);
    }

    private async Task<CustomsDossierDto> HandleCoreAsync(SaveCustomsDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = request.Id is { } id
            ? await store.RequireAsync(id, cancellationToken).ConfigureAwait(false)
            : new CustomsDossier();
        if (request.CustomerContactId.Value is { } contact && !await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("customer_contact_id");
        }

        Apply(dossier, request);
        if (request.Id is null)
        {
            await opener.OpenAsync(dossier, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(dossier);
    }
}
