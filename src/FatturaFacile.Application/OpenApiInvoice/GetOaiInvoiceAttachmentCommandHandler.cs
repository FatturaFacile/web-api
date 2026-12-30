// <copyright file="GetOaiInvoiceAttachmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiInvoiceAttachmentCommand"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="attachments">The attachments.</param>
public sealed class GetOaiInvoiceAttachmentCommandHandler(OaiInvoices invoices, OaiAttachments attachments)
    : IRequestHandler<GetOaiInvoiceAttachmentCommand, OaiFileDto>
{
    /// <inheritdoc/>
    public Task<OaiFileDto> Handle(GetOaiInvoiceAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiFileDto> HandleCoreAsync(GetOaiInvoiceAttachmentCommand request, CancellationToken cancellationToken)
    {
        var row = await invoices.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await attachments.ReadAsync(row, request.Index, cancellationToken).ConfigureAwait(false);
    }
}
