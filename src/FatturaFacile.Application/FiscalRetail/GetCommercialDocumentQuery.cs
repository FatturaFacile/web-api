// <copyright file="GetCommercialDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Shows a commercial document.</summary>
/// <param name="Id">The document.</param>
public sealed record GetCommercialDocumentQuery(Guid Id) : IRequest<CommercialDocumentDto>;
