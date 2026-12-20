// <copyright file="ReceiveInboundEmailCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>
/// Handles <see cref="ReceiveInboundEmailCommand"/>: the recipient names the company, every attachment that can be read is filed and
/// queued on its own, and the ones that cannot are reported back. A message is never stored twice.
/// </summary>
/// <param name="configurations">The cross-tenant reader of the configurations, found only by the secret token of the inbound address.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="jobs">The jobs.</param>
/// <param name="writer">The writer of inbound documents.</param>
/// <param name="starter">The job starter.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="options">The settings of the extraction.</param>
public sealed class ReceiveInboundEmailCommandHandler(
    ICrossTenantReader<OcrConfiguration> configurations,
    ITenantProvider tenants,
    IRepository<OcrExtractionJob> jobs,
    OcrInboundDocumentWriter writer,
    OcrJobStarter starter,
    IUnitOfWork unitOfWork,
    IOptions<OcrExtractionOptions> options)
    : IRequestHandler<ReceiveInboundEmailCommand, OcrInboundEmailResultDto>
{
    /// <inheritdoc/>
    public Task<OcrInboundEmailResultDto> Handle(ReceiveInboundEmailCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static byte[]? Decode(string content, int maxBytes, out string? skipped)
    {
        skipped = null;
        var buffer = new byte[(content.Length * 3 / 4) + 3];
        if (!Convert.TryFromBase64String(content, buffer, out var written))
        {
            skipped = "invalid_base64";
            return null;
        }

        if (written > maxBytes)
        {
            skipped = "too_large";
            return null;
        }

        return buffer[..written];
    }

    private async Task<OcrInboundEmailResultDto> HandleCoreAsync(ReceiveInboundEmailCommand request, CancellationToken cancellationToken)
    {
        var tokens = OcrInboundAddress.Tokens(request.To!);
        var found = tokens.Count == 0
            ? []
            : await configurations.ListAsync(c => tokens.Contains(c.InboundEmailToken), cancellationToken).ConfigureAwait(false);
        var configuration = found.OrderBy(c => c.Id).FirstOrDefault() ?? throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["to"] = ["The recipient is not the inbound address of a company."],
        });

        tenants.SetTenant(configuration.TenantId);
        var accepted = new List<Guid>();
        var skipped = new List<OcrInboundSkippedDto>();
        var attachments = request.Attachments!;
        for (var index = 0; index < attachments.Count; index++)
        {
            var attachment = attachments[index];
            var name = DmsFileRules.NameOf(attachment.FileName!);
            var reference = string.Create(CultureInfo.InvariantCulture, $"{request.MessageId}#{index}");
            var reason = await TryFileAsync(request, attachment, name, reference, accepted, cancellationToken).ConfigureAwait(false);
            if (reason is not null)
            {
                skipped.Add(new OcrInboundSkippedDto(name, reason));
            }
        }

        return new OcrInboundEmailResultDto(accepted.Count, accepted, skipped);
    }

    private async Task<string?> TryFileAsync(
        ReceiveInboundEmailCommand request,
        OcrInboundAttachment attachment,
        string name,
        string reference,
        List<Guid> accepted,
        CancellationToken cancellationToken)
    {
        if (await jobs.AnyAsync(j => j.SourceReference == reference, cancellationToken).ConfigureAwait(false))
        {
            return "duplicate";
        }

        var bytes = Decode(attachment.ContentBase64!, options.Value.InboundMaxAttachmentBytes, out var problem);
        if (bytes is null)
        {
            return problem;
        }

        var declared = attachment.ContentType?.Split(';')[0].Trim().ToLowerInvariant();
        var upload = new DmsUpload(name, bytes);
        var contentType = string.IsNullOrEmpty(declared) || OcrFileRules.AttachmentContentTypes.Contains(declared, StringComparer.Ordinal)
            ? DmsFileRules.ContentTypeOf(upload, OcrFileRules.Attachments)
            : null;
        if (contentType is null)
        {
            return "unsupported_type";
        }

        try
        {
            var document = await writer.CreateAsync(upload, contentType, "Received by e-mail", cancellationToken).ConfigureAwait(false);
            var job = await starter.StartAsync(
                document,
                OcrSourceChannels.Email,
                OcrDocumentCategories.SupplierInvoice,
                item =>
                {
                    item.SourceReference = reference;
                    item.SenderEmail = request.From;
                },
                OcrAudit.EmailReceived,
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            accepted.Add(job.Id);
            return null;
        }
        catch (DomainException)
        {
            unitOfWork.DiscardChanges();
            return "storage_failed";
        }
    }
}
