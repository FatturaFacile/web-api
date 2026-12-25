// <copyright file="VoidIntercompanyManualAdjustmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Voids a manual adjustment.
/// </summary>
/// <param name="Id">The adjustment.</param>
public sealed record VoidIntercompanyManualAdjustmentCommand(Guid Id) : IRequest<IntercompanyManualAdjustmentDto>;
