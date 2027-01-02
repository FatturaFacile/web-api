// <copyright file="SelfBillingFiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The generated files of a run, on a path of its company, supplier and run.</summary>
/// <param name="files">The file store.</param>
public sealed class SelfBillingFiles(IPortalAttachmentStore files)
{
    private static readonly (byte[] Signature, string Extension)[] Signatures =
    [
        ("%PDF-"u8.ToArray(), ".pdf"),
        ([0x89, 0x50, 0x4E, 0x47], ".png"),
        ([0xFF, 0xD8, 0xFF], ".jpg"),
    ];

    /// <summary>The media type of each file kind.</summary>
    /// <param name="format">xml, pdf or json.</param>
    /// <returns>The media type, null for an unknown kind.</returns>
    public static string? ContentType(string format) => format switch
    {
        "xml" => "application/xml",
        "pdf" => "application/pdf",
        "json" => "application/json",
        _ => null,
    };

    /// <summary>The download name of a file of a run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="format">The extension.</param>
    /// <returns>The name.</returns>
    public static string FileName(SelfBillingRun run, string format)
    {
        ArgumentNullException.ThrowIfNull(run);
        var name = new string([.. (run.DocumentNumber ?? run.Id.ToString("N")).Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' ? c : '-')]);
        return name + "." + format;
    }

    /// <summary>Writes a file.</summary>
    /// <param name="run">The run.</param>
    /// <param name="format">The extension.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The path and the SHA-256.</returns>
    public Task<(string Path, string Sha256)> SaveAsync(SelfBillingRun run, string format, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);

        return SaveCoreAsync(run, format, content, cancellationToken);
    }

    /// <summary>Reads a stored file.</summary>
    /// <param name="path">The path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, null when it does not exist.</returns>
    public async Task<byte[]?> ReadAsync(string? path, CancellationToken cancellationToken) =>
        path is null ? null : await files.ReadAsync(path, cancellationToken).ConfigureAwait(false);

    /// <summary>Stores the signed agreement, after checking what it really is.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="content">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The path.</returns>
    public Task<string> SaveAcceptanceAsync(SelfBillingAgreement agreement, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return SaveAcceptanceCoreAsync(agreement, content, cancellationToken);
    }

    private static string? Extension(ReadOnlySpan<byte> bytes)
    {
        foreach (var (signature, extension) in Signatures)
        {
            if (bytes.StartsWith(signature))
            {
                return extension;
            }
        }

        return null;
    }

    private async Task<(string Path, string Sha256)> SaveCoreAsync(SelfBillingRun run, string format, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var path = $"self-billing/{run.TenantId:N}/{run.SupplierId:N}/{run.Id:N}/{FileName(run, format)}";
        await files.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        return (path, Convert.ToHexStringLower(SHA256.HashData(content.Span)));
    }

    private async Task<string> SaveAcceptanceCoreAsync(SelfBillingAgreement agreement, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        if (content.Length > SupplierDocumentIntake.MaxBytes)
        {
            throw SupplierPortalErrors.Invalid("file_too_large", "document", "The file is too large.");
        }

        var extension = Extension(content.Span)
            ?? throw SupplierPortalErrors.Invalid("file_type", "document", "Only PDF, PNG and JPEG files are accepted.");
        var path = $"self-billing/{agreement.TenantId:N}/agreements/{agreement.Id:N}/{Guid.CreateVersion7():N}{extension}";
        await files.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        return path;
    }
}
