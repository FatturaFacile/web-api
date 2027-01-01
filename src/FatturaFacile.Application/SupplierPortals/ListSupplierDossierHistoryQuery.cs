// <copyright file="ListSupplierDossierHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Every document a supplier sent for a requirement.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="RequirementId">The requirement.</param>
public sealed record ListSupplierDossierHistoryQuery(Guid SupplierId, Guid RequirementId) : IRequest<IReadOnlyList<DocumentSubmissionDto>>;
