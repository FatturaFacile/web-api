// <copyright file="ListOriginDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Lists the proofs of origin.</summary>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="Status">The status.</param>
/// <param name="ExpiringWithinDays">The expiring within days.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListOriginDocumentsQuery(Guid? SupplierId, string? DocumentType, string? Status, int? ExpiringWithinDays, int? Page, int? PerPage) : IRequest<GridPagedResult<OriginDocumentDto>>;
