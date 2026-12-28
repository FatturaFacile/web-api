// <copyright file="DownloadInlNotificationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Unicode;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="DownloadInlNotificationQuery"/>.</summary>
/// <param name="notifications">The communications.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class DownloadInlNotificationQueryHandler(IRepository<OccasionalInlNotification> notifications, InlPdfRenderer pdf)
    : IRequestHandler<DownloadInlNotificationQuery, WithholdingExportFile>
{
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };

    /// <inheritdoc/>
    public Task<WithholdingExportFile> Handle(DownloadInlNotificationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WithholdingExportFile> HandleCoreAsync(DownloadInlNotificationQuery request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw WithholdingRecipientErrors.InlNotificationNotFound();
        var name = "inl-communication-" + notification.WorkStartDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        var payload = notification.Payload is null ? [] : JsonNode.Parse(notification.Payload)!.AsObject();
        return request.Format switch
        {
            "xml" => new WithholdingExportFile(Encoding.UTF8.GetBytes(notification.Xml ?? string.Empty), "application/xml", name + ".xml"),
            "json" => new WithholdingExportFile(Encoding.UTF8.GetBytes(payload.ToJsonString(Indented)), "application/json", name + ".json"),
            _ => new WithholdingExportFile(await pdf.RenderAsync(payload, cancellationToken).ConfigureAwait(false), "application/pdf", name + ".pdf"),
        };
    }
}
