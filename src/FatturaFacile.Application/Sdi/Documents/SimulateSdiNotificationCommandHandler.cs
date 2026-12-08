// <copyright file="SimulateSdiNotificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Xml.Linq;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Handles <see cref="SimulateSdiNotificationCommand"/>: fabricates the receipt and feeds it to the processor.
/// </summary>
/// <param name="documents">The envelopes.</param>
/// <param name="configurations">The SDI configurations.</param>
/// <param name="processor">The receipt processor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SimulateSdiNotificationCommandHandler(
    IRepository<FpaDocument> documents,
    IRepository<SdiConfiguration> configurations,
    SdiNotificationProcessor processor,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<SimulateSdiNotificationCommand, FpaDocumentDto>
{
    private const int MessageIdBytes = 6;

    /// <inheritdoc />
    public Task<FpaDocumentDto> Handle(SimulateSdiNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Receipt(FpaDocument document, SimulateSdiNotificationCommand request, DateTime now)
    {
        var identifier = new XElement("IdentificativoSdI", document.SdiIdentifier ?? string.Empty);
        var file = new XElement("NomeFile", document.FileName ?? string.Empty);
        var message = new XElement("MessageId", RandomNumberGenerator.GetHexString(MessageIdBytes * 2, lowercase: true));
        var receipt = request.Type switch
        {
            SdiNotificationTypes.Ns => new XElement(
                "NotificaScarto",
                identifier,
                file,
                message,
                new XElement(
                    "ListaErrori",
                    new XElement(
                        "Errore",
                        new XElement("Codice", request.ErrorCode ?? "00404"),
                        new XElement("Descrizione", request.ErrorDescription ?? "Simulated rejection")))),
            SdiNotificationTypes.Ne => new XElement(
                "NotificaEsito",
                identifier,
                message,
                new XElement("Esito", string.Equals(request.Outcome, "EC02", StringComparison.Ordinal) ? "EC02" : "EC01")),
            SdiNotificationTypes.Rc => new XElement("RicevutaConsegna", identifier, file, new XElement("DataOraConsegna", now), message),
            _ => new XElement("Notifica", identifier, file, message),
        };
        return receipt.ToString(SaveOptions.DisableFormatting);
    }

    private async Task<FpaDocumentDto> HandleCoreAsync(SimulateSdiNotificationCommand request, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FpaDocument), request.Id);
        if (!await configurations.AnyAsync(c => c.TenantId == document.TenantId && c.SandboxSimulatorEnabled, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException(SdiErrors.SandboxDisabledCode, "The sandbox simulator is disabled.");
        }

        var type = request.Type!;
        await processor.ProcessAsync(document, type, Receipt(document, request, clock.UtcNow), cancellationToken).ConfigureAwait(false);
        return mapper.Map<FpaDocumentDto>(document);
    }
}
