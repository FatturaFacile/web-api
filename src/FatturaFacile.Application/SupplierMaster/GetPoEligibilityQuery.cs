// <copyright file="GetPoEligibilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads whether a supplier passes a stage.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Stage">create, approve, issue or payment; issue when omitted.</param>
public sealed record GetPoEligibilityQuery(Guid SupplierId, string? Stage) : IRequest<PoEligibilityDto>;
