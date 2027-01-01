// <copyright file="GetOwnComplianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The required documents of the signed-in supplier with their state.</summary>
/// <param name="Token">The session token.</param>
public sealed record GetOwnComplianceQuery(string? Token) : IRequest<IReadOnlyList<ComplianceMatrixRowDto>>;
