// <copyright file="DocumentAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Finds the documents, stores their files, builds the views and records the accesses.</summary>
/// <param name="documents">The documents.</param>
/// <param name="store">The file store.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="audit">The audit.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DocumentAccess(IRepository<EmployeeDocument> documents, IHrDocumentFileStore store, ITenantProvider tenants, HrAudit audit, IMapper mapper)
{
    /// <summary>Finds a document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No document has this identifier.</exception>
    public async Task<EmployeeDocument> DocumentAsync(Guid id, CancellationToken cancellationToken) =>
        await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.DocumentNotFound();

    /// <summary>Builds the view of a document.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The view.</returns>
    public EmployeeDocumentDto View(EmployeeDocument document) => mapper.Map<EmployeeDocumentDto>(document);

    /// <summary>Saves the file of a new document and fills its file data.</summary>
    /// <param name="document">The new document.</param>
    /// <param name="file">The uploaded file, already validated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task StoreAsync(EmployeeDocument document, EmployeeDocumentUpload file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(file);
        document.FilePath = $"{tenants.TenantId:N}/{document.EmployeeId:N}/{Guid.CreateVersion7():N}.{DocumentFileRules.ExtensionOf(file.FileName)}";
        document.OriginalName = DocumentFileRules.NameOf(file.FileName);
        document.MimeType = DocumentFileRules.ContentTypeOf(file)!;
        document.SizeBytes = file.Content.Length;
        document.ChecksumSha256 = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span));
        return store.SaveAsync(document.FilePath, file.Content, cancellationToken);
    }

    /// <summary>Removes the file of a document whose record could not be saved.</summary>
    /// <param name="document">The document.</param>
    /// <returns>A task.</returns>
    public Task DiscardAsync(EmployeeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return store.DeleteAsync(document.FilePath);
    }

    /// <summary>Reads the file of a document.</summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The file is missing.</exception>
    public Task<byte[]> ReadAsync(EmployeeDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return ReadCoreAsync(document.FilePath, cancellationToken);
    }

    /// <summary>Records that the personnel file was read.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="action">The kind of access.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordReadAsync(Guid employeeId, string action, CancellationToken cancellationToken) =>
        audit.ReadAsync(employeeId.ToString("D"), action, cancellationToken);

    /// <summary>Records a change in the audit ledger.</summary>
    /// <param name="action">The action.</param>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(string action, EmployeeDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["employee_id"] = document.EmployeeId,
            ["document_type"] = document.DocumentType,
            ["version"] = document.Version,
            ["checksum_sha256"] = document.ChecksumSha256,
        };
        return audit.AppendAsync(action, nameof(EmployeeDocument), document.Id, details, cancellationToken);
    }

    private async Task<byte[]> ReadCoreAsync(string path, CancellationToken cancellationToken) =>
        await store.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.DocumentFileMissing();
}
