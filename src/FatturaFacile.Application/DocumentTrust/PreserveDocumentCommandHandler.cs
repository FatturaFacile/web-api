// <copyright file="PreserveDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="PreserveDocumentCommand"/>: reads the current file of a document the caller may see, hashes it and
/// keeps a record; handing over the same content again returns the record that already exists.
/// </summary>
/// <param name="records">The preservation records.</param>
/// <param name="versions">The versions of the documents.</param>
/// <param name="dmsAccess">The access rules of the document manager.</param>
/// <param name="finder">The document finder.</param>
/// <param name="reader">The file reader.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PreserveDocumentCommandHandler(
    IRepository<PreservationRecord> records,
    IRepository<DmsDocumentVersion> versions,
    DmsAccess dmsAccess,
    DmsDocumentFinder finder,
    DmsFileReader reader,
    TrustAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PreserveDocumentCommand, PreservationRecordDto>
{
    /// <summary>The provider of the records written here.</summary>
    public const string InternalProvider = "internal";

    /// <summary>The state of a preserved document.</summary>
    public const string PreservedStatus = "preserved";

    /// <inheritdoc/>
    public Task<PreservationRecordDto> Handle(PreserveDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationRecordDto> HandleCoreAsync(PreserveDocumentCommand request, CancellationToken cancellationToken)
    {
        var viewer = await dmsAccess.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var documentId = request.DocumentId!.Value;
        var document = await finder.RequireVisibleAsync(documentId, viewer, cancellationToken).ConfigureAwait(false);
        var number = document.CurrentVersion;
        var version = (await versions.ListAsync(v => v.DocumentId == documentId && v.VersionNumber == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DmsDocumentErrors.FileNotFound();
        var file = await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
        var sha256 = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span));
        var existing = (await records.ListAsync(r => r.DocumentId == documentId && r.ContentSha256 == sha256, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return mapper.Map<PreservationRecordDto>(existing);
        }

        var record = new PreservationRecord
        {
            DocumentId = documentId,
            DocumentType = PreservationDocumentClasses.Document,
            Provider = InternalProvider,
            Status = PreservedStatus,
            Reference = string.Create(CultureInfo.InvariantCulture, $"v{number}"),
            ContentSha256 = sha256,
        };
        await records.AddAsync(record, cancellationToken).ConfigureAwait(false);
        await audit.AppendRecordAsync(
            TrustAudit.Preserved,
            record,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["document_id"] = documentId, ["version"] = number, ["content_sha256"] = sha256 },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PreservationRecordDto>(record);
    }
}
