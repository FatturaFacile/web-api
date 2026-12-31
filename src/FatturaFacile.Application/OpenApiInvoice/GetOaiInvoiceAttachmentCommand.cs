// <copyright file="GetOaiInvoiceAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Gets an attachment of an invoice, fetching and keeping it first when needed.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Index">The position in the list of attachments.</param>
public sealed record GetOaiInvoiceAttachmentCommand(Guid Id, int Index) : IRequest<OaiFileDto>;
