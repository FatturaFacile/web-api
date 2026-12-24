// <copyright file="StoreCustomsDossierDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="StoreCustomsDossierDocumentCommand"/>.</summary>
/// <param name="store">The dossiers.</param>
/// <param name="documents">The files.</param>
/// <param name="files">The file store.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StoreCustomsDossierDocumentCommandHandler(CustomsDossierStore store, IRepository<CustomsDossierDocument> documents, ICustomsFileStore files, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<StoreCustomsDossierDocumentCommand, CustomsDossierDocumentDto>
{
    private const int NameLength = 250;

    /// <inheritdoc/>
    public Task<CustomsDossierDocumentDto> Handle(StoreCustomsDossierDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>Gets the lower case extension; the validator has already limited it to the accepted ones.</summary>
    /// <param name="name">The file name.</param>
    /// <returns>The extension with its dot.</returns>
    private static string Extension(string name) => string.Concat(Path.GetExtension(name).Select(char.ToLowerInvariant));

    private async Task<CustomsDossierDocumentDto> HandleCoreAsync(StoreCustomsDossierDocumentCommand request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var name = Path.GetFileName(request.FileName!.Replace('\\', '/'));
        var document = new CustomsDossierDocument
        {
            DossierId = dossier.Id,
            DocumentKind = request.DocumentKind!,
            FileName = name.Length > NameLength ? name[..NameLength] : name,
            Sha256 = Convert.ToHexStringLower(SHA256.HashData(request.Content.Span)),
        };
        document.StoragePath = $"customs/{dossier.TenantId}/dossiers/{dossier.Id}/{document.Id}{Extension(name)}";
        await files.SaveAsync(document.StoragePath, request.Content, cancellationToken).ConfigureAwait(false);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomsDossierDocumentDto>(document);
    }
}
