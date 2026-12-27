// <copyright file="ValidateOaiInvoiceXmlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ValidateOaiInvoiceXmlCommand"/>. A refused document is a result, not an error.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
public sealed class ValidateOaiInvoiceXmlCommandHandler(OaiStore store, OaiGatewayClient gateway)
    : IRequestHandler<ValidateOaiInvoiceXmlCommand, OaiInvoiceXmlCheckDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceXmlCheckDto> Handle(ValidateOaiInvoiceXmlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiInvoiceXmlCheckDto> HandleCoreAsync(ValidateOaiInvoiceXmlCommand request, CancellationToken cancellationToken)
    {
        var xml = request.Xml ?? string.Empty;
        var document = OaiFatturaXml.Inspect(xml);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.TrySendAsync(gateway.Open(setting), OaiGatewayRequest.ValidateItalianInvoice(xml), cancellationToken).ConfigureAwait(false);
        if (reply.IsSuccess)
        {
            var record = reply.Record;
            return new OaiInvoiceXmlCheckDto(OaiText.ReadBool(record, "valid") ?? true, OaiText.Read(record, "message"), Details: null, document);
        }

        JsonElement? errors = reply.Body?["data"] is { } data ? JsonSerializer.SerializeToElement(data) : null;
        return reply.Status is 400 or 422
            ? new OaiInvoiceXmlCheckDto(Valid: false, reply.ErrorMessage, errors, document)
            : throw OaiErrors.FromReply(reply);
    }
}
