// <copyright file="GetCustomsDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Customs.Quotes;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="GetCustomsDossierQuery"/>.</summary>
/// <param name="store">The dossiers.</param>
/// <param name="documents">The files.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="declarationStore">The presentation of a declaration.</param>
/// <param name="quoteStore">The quotes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCustomsDossierQueryHandler(CustomsDossierStore store, IRepository<CustomsDossierDocument> documents, IRepository<CustomsDossierDelivery> deliveries, IRepository<CustomsDeclaration> declarations, CustomsDeclarationStore declarationStore, CustomsQuoteStore quoteStore, IMapper mapper)
    : IRequestHandler<GetCustomsDossierQuery, CustomsDossierDto>
{
    /// <inheritdoc/>
    public Task<CustomsDossierDto> Handle(GetCustomsDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDossierDto> HandleCoreAsync(GetCustomsDossierQuery request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = dossier.Id;
        var charges = await store.ChargesAsync(id, cancellationToken).ConfigureAwait(false);
        var files = await documents.ListAsync(d => d.DossierId == id, cancellationToken).ConfigureAwait(false);
        var parts = await deliveries.ListAsync(d => d.DossierId == id, cancellationToken).ConfigureAwait(false);
        var linked = await declarations.ListAsync(d => d.DossierId == id, cancellationToken).ConfigureAwait(false);
        var quotes = await quoteStore.OfDossierAsync(id, cancellationToken).ConfigureAwait(false);
        return store.Present(dossier) with
        {
            Charges = [.. charges.Select(store.Present)],
            Documents = [.. files.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id).Select(mapper.Map<CustomsDossierDocumentDto>)],
            Deliveries = [.. parts.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id).Select(mapper.Map<CustomsDossierDeliveryDto>)],
            Declarations = [.. linked.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id).Select(d => declarationStore.Present(d, lines: null))],
            Quotes = quotes,
        };
    }
}
