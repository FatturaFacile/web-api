// <copyright file="UnavailableRopaRegistryExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Privacy.Governance.Ropa;

namespace FatturaFacile.Infrastructure.Privacy;

/// <summary>
/// The default register exporter: the PDF and Excel renderers of Laravel (DomPDF, OpenSpout) have no counterpart in the
/// platform yet, so every export answers 503 "privacy_export_unavailable". Register an <see cref="IRopaRegistryExporter"/>
/// before the infrastructure to render the files.
/// </summary>
public sealed class UnavailableRopaRegistryExporter : IRopaRegistryExporter
{
    /// <inheritdoc/>
    public Task<RopaExportFile> ExportAsync(string format, IReadOnlyList<RopaRecordDto> records, string companyName, CancellationToken cancellationToken) =>
        throw new ServiceUnavailableException("privacy_export_unavailable", "The processing activity register export is not available.");
}
