// <copyright file="ListDocumentRequirementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The document requirements.</summary>
/// <param name="Country">The country.</param>
public sealed record ListDocumentRequirementsQuery(string? Country) : IRequest<IReadOnlyList<DocumentRequirementDto>>;
