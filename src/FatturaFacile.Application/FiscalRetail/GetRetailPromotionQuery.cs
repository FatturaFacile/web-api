// <copyright file="GetRetailPromotionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gets a promotion.</summary>
/// <param name="Id">The promotion.</param>
public sealed record GetRetailPromotionQuery(Guid Id) : IRequest<RetailPromotionDto>;
