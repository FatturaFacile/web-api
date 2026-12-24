// <copyright file="ExportOssReturnXmlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="ExportOssReturnXmlCommand"/>; an invalid document is never stored.</summary>
/// <param name="store">The returns.</param>
/// <param name="files">The files.</param>
/// <param name="returns">The returns repository.</param>
/// <param name="tracker">The settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportOssReturnXmlCommandHandler(
    OssReturnStore store,
    IRepository<TaxEngineOssXmlFile> files,
    IRepository<TaxEngineOssReturn> returns,
    TaxThresholdTracker tracker,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportOssReturnXmlCommand, OssXmlExportDto>
{
    /// <inheritdoc/>
    public Task<OssXmlExportDto> Handle(ExportOssReturnXmlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OssXmlExportDto> HandleCoreAsync(ExportOssReturnXmlCommand request, CancellationToken cancellationToken)
    {
        var row = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.LinesAsync(row.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(row.Status, OssReturnStatuses.Draft, StringComparison.Ordinal) || lines.Count == 0)
        {
            throw TaxEngineErrors.ReturnNotReady();
        }

        var settings = await tracker.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var identification = string.IsNullOrEmpty(settings.VatIdentificationNumber)
            ? (await tracker.CompanyAsync(cancellationToken).ConfigureAwait(false))?.VatNumber
            : settings.VatIdentificationNumber;
        if (string.IsNullOrEmpty(identification))
        {
            throw TaxEngineErrors.IdentificationNumberMissing();
        }

        var xml = OssXmlBuilder.Build(row, lines, identification, clock.UtcNow);
        if (OssXmlBuilder.Validate(xml).Count > 0)
        {
            throw TaxEngineErrors.OssXmlInvalid();
        }

        var file = new TaxEngineOssXmlFile
        {
            FileName = OssXmlBuilder.FileName(row),
            SchemaVersion = OssXmlBuilder.SchemaVersion,
            Sha256Checksum = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml))),
            XsdValid = true,
            XmlPayload = xml,
        };
        await files.AddAsync(file, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(row.Status, OssReturnStatuses.Submitted, StringComparison.Ordinal))
        {
            row.ExportedXmlFileId = file.Id;
            row.Status = OssReturnStatuses.Exported;
            returns.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new OssXmlExportDto(file.Id, file.FileName, file.SchemaVersion, file.Sha256Checksum, file.XsdValid, "/api/v1/tax-engine/oss-returns/" + row.Id.ToString("D") + "/xml");
    }
}
