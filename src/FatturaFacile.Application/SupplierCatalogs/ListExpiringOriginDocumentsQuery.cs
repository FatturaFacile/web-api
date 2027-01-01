// <copyright file="ListExpiringOriginDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Lists the active proofs that expired or expire within some days.</summary>
/// <param name="Days">The days.</param>
public sealed record ListExpiringOriginDocumentsQuery(int? Days) : IRequest<IReadOnlyList<OriginDocumentDto>>;
