// <copyright file="VoidCommercialDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Cancels a whole sale document with a void document.</summary>
/// <param name="Id">The sale document.</param>
public sealed record VoidCommercialDocumentCommand(Guid Id) : IRequest<CommercialDocumentDto>;
