// <copyright file="GetComplianceCatalogueQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The standard document templates.</summary>
public sealed record GetComplianceCatalogueQuery : IRequest<IReadOnlyList<ComplianceCatalogueEntryDto>>;
