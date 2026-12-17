// <copyright file="GetViewerManifestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Viewer;

/// <summary>Reads the viewer manifest.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="items">The items.</param>
/// <param name="translator">The translator.</param>
public sealed class GetViewerManifestQueryHandler(IRepository<ItemRevision> revisions, IRepository<ManufacturingItem> items, ITranslator translator)
    : IRequestHandler<GetViewerManifestQuery, ViewerManifestDto>
{
    /// <inheritdoc/>
    public Task<ViewerManifestDto> Handle(GetViewerManifestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ViewerManifestDto> HandleCoreAsync(GetViewerManifestQuery request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
        var item = await items.GetByIdAsync(revision.ItemId, cancellationToken).ConfigureAwait(false);
        var obsolete = revision.IsObsoleteForMes;
        var label = obsolete
            ? await translator.TranslateAsync("plm.viewer.obsolete_watermark", cancellationToken: cancellationToken).ConfigureAwait(false) ?? "OBSOLETE"
            : null;
        var parts = PlmJson.Read(revision.EbomStructureJson) is { ValueKind: JsonValueKind.Object } structure && structure.TryGetProperty("parts", out var found)
            ? found
            : PlmJson.ReadList(json: null);
        return new ViewerManifestDto
        {
            RevisionId = revision.Id,
            ItemCode = item?.ItemCode ?? revision.EngineeringPartNumber,
            ItemName = item?.Name ?? revision.Description,
            RevisionCode = revision.Revision,
            LifecycleState = revision.LifecycleState,
            IsObsolete = obsolete,
            ObsoleteWatermark = obsolete,
            WatermarkLabel = label,
            TechnicalFileRef = revision.TechnicalFileRef,
            Attachments = PlmJson.ReadList(revision.CadDrawingPdfAndStepFileIds),
            EbomParts = parts,
        };
    }
}
