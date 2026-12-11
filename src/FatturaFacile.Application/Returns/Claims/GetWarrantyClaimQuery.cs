// <copyright file="GetWarrantyClaimQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Gets a warranty claim ("GET /api/v1/returns/claims/{id}").
/// </summary>
/// <param name="Id">The claim.</param>
public sealed record GetWarrantyClaimQuery(Guid Id) : IQuery<WarrantyClaimDto>;
