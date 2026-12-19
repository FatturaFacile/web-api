// <copyright file="ScanReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ScanReceiptCommand"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="store">The file store.</param>
/// <param name="tenants">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class ScanReceiptCommandHandler(
    IRepository<ExpenseReceipt> receipts,
    IRepository<ExpenseLine> lines,
    ExpenseActors actors,
    ExpenseReportAccess access,
    IExpenseReceiptStore store,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<ScanReceiptCommand, ExpenseReceiptScanDto>
{
    /// <summary>The source of a text the client read from the receipt.</summary>
    public const string ClientProvider = "client";

    /// <summary>The source of a text file.</summary>
    public const string TextProvider = "text";

    /// <inheritdoc/>
    public Task<ExpenseReceiptScanDto> Handle(ScanReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static (string? Text, string? Provider) TextOf(ScanReceiptCommand request, ReceiptUpload file, string mime)
    {
        if (!string.IsNullOrWhiteSpace(request.OcrText))
        {
            return (request.OcrText, ClientProvider);
        }

        return string.Equals(mime, "text/plain", StringComparison.Ordinal)
            ? (Encoding.UTF8.GetString(file.Content.Span), TextProvider)
            : (null, null);
    }

    private async Task<ExpenseReceiptScanDto> HandleCoreAsync(ScanReceiptCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        if (request.ExpenseReportId is { } reportId)
        {
            _ = await access.RequireAsync(reportId, viewer, cancellationToken).ConfigureAwait(false);
        }

        var file = request.File!;
        var mime = ExpenseReceiptRules.ContentTypeOf(file)!;
        var sha = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span));
        var existing = (await receipts.ListAsync(r => r.Sha256 == sha, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.Id).FirstOrDefault();
        var duplicateLines = (await lines.ListAsync(l => l.ReceiptSha256 == sha, cancellationToken).ConfigureAwait(false)).Select(l => l.Id).Order().ToList();
        var (text, provider) = TextOf(request, file, mime);
        var extraction = ExpenseReceiptParser.Parse(text);
        var receipt = existing ?? new ExpenseReceipt
        {
            Sha256 = sha,
            Path = $"{tenants.TenantId ?? Guid.Empty:N}/expense-management/{clock.GetUtcNow().ToString("yyyyMM", CultureInfo.InvariantCulture)}/{Guid.CreateVersion7():N}.{ReceiptRules.ExtensionOf(file.FileName)}",
            OriginalName = ReceiptRules.NameOf(file.FileName),
            MimeType = mime,
            SizeBytes = file.Content.Length,
        };
        if (text is not null)
        {
            receipt.OcrProvider = provider;
            receipt.OcrConfidence = ExpenseReceiptParser.Confidence(extraction);
            receipt.OcrPayloadJson = JsonSerializer.Serialize(extraction);
        }

        if (existing is null)
        {
            await store.SaveAsync(receipt.Path, file.Content, cancellationToken).ConfigureAwait(false);
            await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            receipts.Update(receipt);
        }

        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            if (existing is null)
            {
                await store.DeleteAsync(receipt.Path).ConfigureAwait(false);
            }

            throw;
        }

        return new ExpenseReceiptScanDto
        {
            ReceiptId = receipt.Id,
            Sha256 = receipt.Sha256,
            OriginalName = receipt.OriginalName,
            MimeType = receipt.MimeType,
            SizeBytes = receipt.SizeBytes,
            Duplicate = existing is not null,
            DuplicateLineIds = duplicateLines,
            Provider = text is null ? null : provider,
            Confidence = ExpenseReceiptParser.Confidence(extraction),
            Extracted = extraction,
        };
    }
}
