// <copyright file="RetransmitCommercialDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Sends a document whose transmission failed again, with the same key.</summary>
/// <param name="Id">The document.</param>
public sealed record RetransmitCommercialDocumentCommand(Guid Id) : IRequest<CommercialDocumentDto>;
