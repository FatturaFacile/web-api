// <copyright file="GetHiveQrSheetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetHiveQrSheetQuery"/>.
/// </summary>
/// <param name="hives">The hives.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="kit">The document support.</param>
/// <param name="encoder">The QR code encoder.</param>
public sealed class GetHiveQrSheetQueryHandler(
    IRepository<Hive> hives,
    IRepository<Apiary> apiaries,
    BeekeepingDocumentKit kit,
    IQrCodeEncoder encoder)
    : IRequestHandler<GetHiveQrSheetQuery, BeekeepingFile>
{
    /// <inheritdoc/>
    public Task<BeekeepingFile> Handle(GetHiveQrSheetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BeekeepingFile> HandleCoreAsync(GetHiveQrSheetQuery request, CancellationToken cancellationToken)
    {
        const int maxLabels = 400;
        var byApiary = !string.IsNullOrEmpty(request.ApiaryId);

        // A malformed identifier matches nothing.
        _ = Guid.TryParse(request.ApiaryId, out var apiaryId);
        var byHive = request.HiveIds.Count > 0;
        var hiveIds = request.HiveIds.Select(value => Guid.TryParse(value, out var id) ? id : Guid.Empty).ToList();
        var found = await hives
            .ListAsync(h => (!byApiary || h.ApiaryId == apiaryId) && (!byHive || hiveIds.Contains(h.Id)), cancellationToken)
            .ConfigureAwait(false);
        var selected = found.OrderBy(h => h.Code, StringComparer.Ordinal).Take(maxLabels).ToList();
        var standIds = selected.Select(h => h.ApiaryId).Distinct().ToList();
        var stands = await apiaries.ListAsync(a => standIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var names = stands.ToDictionary(a => a.Id, a => a.Name);
        var root = request.PublicBaseUrl.TrimEnd('/') + "/api/v1/beekeeping/hives/by-qr/";
        var labels = selected.ConvertAll(h => new HiveLabel(h.Code, names.GetValueOrDefault(h.ApiaryId, string.Empty), encoder.Encode(root + h.QrToken)));
        var title = await kit.TextAsync("qr_sheet_title", cancellationToken).ConfigureAwait(false);
        return new BeekeepingFile(BeekeepingLabelPdf.QrSheet(title, labels), BeekeepingFile.Pdf, "hive-qr-sheet.pdf");
    }
}
