// <copyright file="UpdateRetailPromotionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Changes a promotion: only the fields sent change.</summary>
/// <param name="Id">The promotion.</param>
/// <param name="Input">The fields.</param>
/// <param name="Sent">The wire names of the fields sent.</param>
public sealed record UpdateRetailPromotionCommand(Guid Id, RetailPromotionInput Input, IReadOnlySet<string> Sent) : IRequest<RetailPromotionDto>;
