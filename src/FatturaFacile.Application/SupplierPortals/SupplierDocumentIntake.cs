// <copyright file="SupplierDocumentIntake.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Checks and stores a provided document; the caller saves.</summary>
/// <param name="requirements">The requirements.</param>
/// <param name="submissions">The documents.</param>
/// <param name="files">The file store.</param>
public sealed class SupplierDocumentIntake(
    IRepository<SupplierDocumentRequirement> requirements,
    IRepository<SupplierDocumentSubmission> submissions,
    IPortalAttachmentStore files)
{
    /// <summary>The largest file.</summary>
    public const int MaxBytes = 10 * 1024 * 1024;

    /// <summary>Stores a document.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="content">The document.</param>
    /// <param name="via">buyer or portal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The submission and its requirement.</returns>
    public Task<(SupplierDocumentSubmission Submission, SupplierDocumentRequirement Requirement)> AddAsync(Supplier supplier, DocumentContent content, string via, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(content);
        return AddCoreAsync(supplier, content, via, cancellationToken);
    }

    private static (string Extension, string Type) Sniff(ReadOnlySpan<byte> bytes)
    {
        // The media type comes from the first bytes, never from what the client declares.
        if (bytes.StartsWith("%PDF-"u8))
        {
            return (".pdf", "application/pdf");
        }

        if (bytes.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]))
        {
            return (".png", "image/png");
        }

        return bytes.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])
            ? (".jpg", "image/jpeg")
            : throw SupplierPortalErrors.Invalid("file_type", "file", "Only PDF, PNG and JPEG files are accepted.");
    }

    private async Task<(SupplierDocumentSubmission Submission, SupplierDocumentRequirement Requirement)> AddCoreAsync(Supplier supplier, DocumentContent content, string via, CancellationToken cancellationToken)
    {
        var requirement = await requirements.GetByIdAsync(content.RequirementId, cancellationToken).ConfigureAwait(false)
            ?? throw SupplierPortalErrors.Invalid("requirement_unknown", "requirement_id", "Unknown requirement.");
        if (requirement.RequiresExpiry && content.ExpiresAt is null)
        {
            throw SupplierPortalErrors.Invalid("expiry_required", "expires_at", "An expiry date is required.");
        }

        if (content.IssuedAt is { } issued && content.ExpiresAt is { } expires && expires < issued)
        {
            throw SupplierPortalErrors.Invalid("expiry_before_issue", "expires_at", "The expiry date precedes the issue date.");
        }

        var submission = new SupplierDocumentSubmission
        {
            SupplierId = supplier.Id,
            RequirementId = requirement.Id,
            Status = SupplierPortalVocabulary.Submitted,
            Reference = content.Reference,
            IssuedAt = content.IssuedAt,
            ExpiresAt = content.ExpiresAt,
            Notes = content.Notes,
            SubmittedVia = via,
        };
        submission.AssignTenant(supplier.TenantId);
        if (!content.File.IsEmpty)
        {
            await StoreAsync(submission, content, cancellationToken).ConfigureAwait(false);
        }

        await submissions.AddAsync(submission, cancellationToken).ConfigureAwait(false);
        return (submission, requirement);
    }

    private async Task StoreAsync(SupplierDocumentSubmission submission, DocumentContent content, CancellationToken cancellationToken)
    {
        if (content.File.Length > MaxBytes)
        {
            throw SupplierPortalErrors.Invalid("file_too_large", "file", "The file is too large.");
        }

        var (extension, type) = Sniff(content.File.Span);
        var path = $"supplier-portal/{submission.TenantId:N}/{submission.SupplierId:N}/{submission.Id:N}{extension}";
        await files.SaveAsync(path, content.File, cancellationToken).ConfigureAwait(false);
        var name = Path.GetFileName(content.FileName ?? string.Empty);
        submission.FilePath = path;
        submission.OriginalName = name.Length is 0 or > 255 ? "document" + extension : name;
        submission.MimeType = type;
        submission.FileSize = content.File.Length;
    }
}
