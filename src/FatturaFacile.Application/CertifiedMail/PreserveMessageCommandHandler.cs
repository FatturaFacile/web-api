// <copyright file="PreserveMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="PreserveMessageCommand"/>: the envelope files, the receipts and a custody manifest become the
/// documents of a draft preservation batch, which is sealed and dispatched with the digital preservation routes.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="deadlines">The deadlines.</param>
/// <param name="batches">The preservation batches.</param>
/// <param name="packages">The preservation packages.</param>
/// <param name="items">The preserved documents.</param>
/// <param name="files">The envelope store.</param>
/// <param name="vault">The encrypted archive.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="views">The views.</param>
/// <param name="tenant">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one hand-over, injected.")]
public sealed class PreserveMessageCommandHandler(
    IRepository<CertifiedMessage> messages,
    IRepository<CertifiedReceipt> receipts,
    IRepository<LegalDeadline> deadlines,
    IRepository<PreservationBatch> batches,
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    ICertifiedMailFileStore files,
    IDmsVault vault,
    DigitalPreservationAudit audit,
    CertifiedMailViews views,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PreserveMessageCommand, MessageDetailDto>
{
    /// <inheritdoc/>
    public Task<MessageDetailDto> Handle(PreserveMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Hash(ReadOnlySpan<byte> content) => Convert.ToHexStringLower(SHA256.HashData(content));

    private static string BundleHash(CertifiedMessage message, IEnumerable<CertifiedReceipt> proofs) =>
        Hash(Encoding.UTF8.GetBytes(string.Join(
            '\n',
            new[] { message.EmlSha256, message.PostacertSha256, message.DaticertSha256, message.SignatureSha256 }
                .Concat(proofs.Select(r => r.RawSha256))
                .Where(h => !string.IsNullOrEmpty(h)))));

    private async Task<MessageDetailDto> HandleCoreAsync(PreserveMessageCommand request, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        if (string.Equals(message.PreservationState, CertifiedMailVocabulary.PreservationBatched, StringComparison.Ordinal)
            || string.Equals(message.PreservationState, CertifiedMailVocabulary.PreservationPreserved, StringComparison.Ordinal))
        {
            throw CertifiedMailErrors.AlreadyPreserved();
        }

        var proofs = (await receipts.ListAsync(r => r.MessageId == message.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.IssuedAt).ThenBy(r => r.Id).ToList();
        var documents = await DocumentsAsync(message, proofs, cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("The preservation archive needs a tenant.");
        var date = DateOnly.FromDateTime(message.ReceivedAt ?? message.CreatedAt ?? clock.UtcNow);
        var count = await batches.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var number = string.Create(CultureInfo.InvariantCulture, $"PB-{clock.UtcNow.Year}-{count + 1:D5}");
        var package = new PreservationPackage
        {
            DocumentClass = PreservationDocumentClasses.Other,
            Name = number,
            Status = PreservationPackageStatuses.Open,
            PeriodFrom = date,
            PeriodTo = date,
        };
        var stored = new List<PreservationItem>(documents.Count);
        try
        {
            await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);
            foreach (var (name, type, kind, content) in documents)
            {
                var receipt = await vault.StoreAsync(tenantId, content, cancellationToken).ConfigureAwait(false);
                var item = new PreservationItem
                {
                    PackageId = package.Id,
                    Sequence = stored.Count + 1,
                    DocumentClass = package.DocumentClass,
                    SourceType = PreservationSourceTypes.CertifiedMessage,
                    SourceId = message.Id,
                    FileName = name,
                    MimeType = type,
                    SizeBytes = content.Length,
                    Sha256 = Hash(content),
                    StoragePath = receipt.StoragePath,
                    DocumentType = kind,
                    DocumentDate = date,
                    DocumentNumber = message.PecMessageId,
                    CounterpartName = message.FromAddress,
                };
                stored.Add(item);
                await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            }

            package.ItemsCount = stored.Count;
            package.TotalBytes = stored.Sum(i => i.SizeBytes);
            var batch = new PreservationBatch
            {
                PackageId = package.Id,
                BatchNumber = number,
                Jurisdiction = CertifiedMailVocabulary.IsSwissPlatform(message.ProviderType) ? PreservationJurisdictions.Switzerland : PreservationJurisdictions.Italy,
                DocumentCategory = package.DocumentClass,
                PeriodFrom = date,
                PeriodTo = date,
                Status = PreservationBatchStatuses.Draft,
            };
            await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
            await audit.AppendBatchAsync(
                DigitalPreservationAudit.BatchCreated,
                batch,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["batch_number"] = number,
                    ["jurisdiction"] = batch.Jurisdiction,
                    ["document_category"] = batch.DocumentCategory,
                    ["items"] = stored.Count,
                },
                cancellationToken).ConfigureAwait(false);
            message.PreservationState = CertifiedMailVocabulary.PreservationBatched;
            message.PreservationBatchId = batch.Id;
            message.PreservationHash = BundleHash(message, proofs);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception)
        {
            foreach (var item in stored)
            {
                await vault.DeleteAsync(item.StoragePath).ConfigureAwait(false);
            }

            throw;
        }

        return await views.DetailAsync(message.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<(string Name, string Type, string Kind, byte[] Content)>> DocumentsAsync(
        CertifiedMessage message,
        List<CertifiedReceipt> proofs,
        CancellationToken cancellationToken)
    {
        var swiss = CertifiedMailVocabulary.IsSwissPlatform(message.ProviderType);
        var sources = new List<(string? Path, string Name, string Type, string Kind)>
        {
            (message.EmlPath, "message.eml", "message/rfc822", "POSTA_ELETTRONICA_CERTIFICATA"),
            (message.DaticertPath, "daticert.xml", "application/xml", "DATICERT_PEC"),
            (message.SignaturePath, "smime.p7s", "application/pkcs7-signature", "FIRMA_SMIME_PEC"),
        };
        sources.AddRange(proofs.Select(r => (
            r.RawPath,
            $"receipt-{r.ReceiptType}-{r.Id:N}.eml",
            "message/rfc822",
            swiss ? "RICEVUTA_PIATTAFORMA_CH" : "RICEVUTA_PEC")));
        var documents = new List<(string Name, string Type, string Kind, byte[] Content)>();
        foreach (var (path, name, type, kind) in sources)
        {
            if (path is not null && await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) is { Length: > 0 } content)
            {
                documents.Add((name, type, kind, content));
            }
        }

        documents.Add(("custody-manifest.json", "application/json", "REGISTRO_CUSTODIA_PEC", await ManifestAsync(message, proofs, cancellationToken).ConfigureAwait(false)));
        return documents;
    }

    private async Task<byte[]> ManifestAsync(CertifiedMessage message, List<CertifiedReceipt> proofs, CancellationToken cancellationToken)
    {
        var terms = await deadlines.ListAsync(d => d.MessageId == message.Id, cancellationToken).ConfigureAwait(false);
        return Encoding.UTF8.GetBytes(CertifiedMailJson.Write(new
        {
            Message = new
            {
                message.Id,
                message.MessageId,
                message.PecMessageId,
                message.Direction,
                message.ProviderType,
                message.Subject,
                From = message.FromAddress,
                To = CertifiedMailJson.ReadList(message.ToAddresses),
                message.ReceivedAt,
            },
            Hashes = new { Eml = message.EmlSha256, Postacert = message.PostacertSha256, Daticert = message.DaticertSha256, Signature = message.SignatureSha256 },
            message.SignatureStatus,
            Signature = CertifiedMailJson.Read(message.SignatureDetails),
            Receipts = proofs.Select(r => new { Type = r.ReceiptType, r.IssuedAt, r.Identifier, r.Issuer, Sha256 = r.RawSha256, r.SignatureStatus, r.ProofToken }),
            Deadlines = terms.Select(d => new { Rule = d.RuleCode, d.StartDate, d.DueAt, d.Status, d.ResolvedAt }),
            Workflow = new { message.TriageStatus, message.AssignedUserId, message.TakenChargeAt, message.AcknowledgedBy, message.EscalationLevel },
            GeneratedAt = clock.UtcNow,
        }));
    }
}
