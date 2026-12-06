// <copyright file="UnavailablePayablesAgingExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Payables;

namespace FatturaFacile.Infrastructure.Payables;

/// <summary>
/// The default payables aging exporter: no PDF or spreadsheet renderer is configured, so both exports answer 503.
/// </summary>
public sealed class UnavailablePayablesAgingExporter : IPayablesAgingExporter
{
    /// <summary>
    /// The error code reported while no renderer is configured.
    /// </summary>
    public const string UnavailableCode = "payables_aging_export_unavailable";

    /// <inheritdoc />
    public Task<PayablesFile> PdfAsync(PayablesAgingReport report, string locale, CancellationToken cancellationToken) => Unavailable();

    /// <inheritdoc />
    public Task<PayablesFile> XlsxAsync(PayablesAgingReport report, string locale, CancellationToken cancellationToken) => Unavailable();

    private static Task<PayablesFile> Unavailable() =>
        Task.FromException<PayablesFile>(new ServiceUnavailableException(UnavailableCode, "No renderer is configured to export the payables aging."));
}
