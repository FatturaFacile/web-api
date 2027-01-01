// <copyright file="SeedDocumentRequirementsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Adds the usual requirements of a country that are still missing.</summary>
/// <param name="Country">The country.</param>
public sealed record SeedDocumentRequirementsCommand(string Country) : IRequest<IReadOnlyList<DocumentRequirementDto>>;
