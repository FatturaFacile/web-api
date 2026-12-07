// <copyright file="ExportSwissVatXmlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="ExportSwissVatXmlCommand"/>: the XML of a calculated return is built and validated
/// (<see cref="SwissVatXmlPreparer"/>) and stored with its SHA-256 checksum, also when the validation finds errors (the export keeps
/// them). A return that was not calculated is refused (422).
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="exports">The export repository.</param>
/// <param name="preparer">The XML preparer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportSwissVatXmlCommandHandler(
    IRepository<SwissVatReturn> returns,
    IRepository<SwissVatXmlExport> exports,
    SwissVatXmlPreparer preparer,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ExportSwissVatXmlCommand, SwissVatXmlExportDto>
{
    /// <inheritdoc/>
    public Task<SwissVatXmlExportDto> Handle(ExportSwissVatXmlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatXmlExportDto> HandleCoreAsync(ExportSwissVatXmlCommand command, CancellationToken cancellationToken)
    {
        var swissReturn = await returns.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ReturnMissing();
        if (string.Equals(swissReturn.Status, SwissVatVocabulary.ReturnDraft, StringComparison.Ordinal))
        {
            throw SwissVatRefusals.NotCalculated();
        }

        var document = await preparer.PrepareAsync(swissReturn, cancellationToken).ConfigureAwait(false);
        var xml = document.Xml.Trim();
        var checksum = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml)));
        var export = new SwissVatXmlExport(swissReturn.Id, swissReturn.AccountingMethod, swissReturn.PeriodLabel, "swiss-vat-" + swissReturn.PeriodLabel + ".xml", xml, checksum, clock.UtcNow);
        export.RecordValidation(document.Validation.XsdValid, document.Quadratura.Passed, SwissVatReturnJson.Serialize(document.Validation.Errors));
        await exports.AddAsync(export, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatXmlExportDto.From(export);
    }
}
