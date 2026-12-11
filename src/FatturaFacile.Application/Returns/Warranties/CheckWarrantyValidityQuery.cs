// <copyright file="CheckWarrantyValidityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Checks whether a warranty covers a claim on a date ("GET /api/v1/returns/warranties/{id}/validity").
/// </summary>
/// <param name="Id">The warranty.</param>
/// <param name="On">The date of the claim as "yyyy-MM-dd", today when omitted.</param>
public sealed record CheckWarrantyValidityQuery(Guid Id, string? On) : IQuery<WarrantyValidityDto>;
