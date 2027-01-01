// <copyright file="GetOwnDossierFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A file of the signed-in supplier.</summary>
/// <param name="Token">The session token.</param>
/// <param name="Id">The document.</param>
public sealed record GetOwnDossierFileQuery(string? Token, Guid Id) : IRequest<SupplierDocumentFile>;
