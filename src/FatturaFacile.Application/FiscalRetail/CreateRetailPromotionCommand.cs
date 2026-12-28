// <copyright file="CreateRetailPromotionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Creates a promotion.</summary>
/// <param name="Input">The fields.</param>
public sealed record CreateRetailPromotionCommand(RetailPromotionInput Input) : IRequest<RetailPromotionDto>;
