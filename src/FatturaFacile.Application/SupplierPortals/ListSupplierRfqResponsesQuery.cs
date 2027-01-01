// <copyright file="ListSupplierRfqResponsesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The requests for quotation with the answers of the suppliers.</summary>
/// <param name="Status">issued, awarded or cancelled.</param>
public sealed record ListSupplierRfqResponsesQuery(string? Status) : IRequest<IReadOnlyList<SupplierRfqSummaryDto>>;
