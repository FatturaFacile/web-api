// <copyright file="ListShiftsNeedingAttentionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>Lists the planned shifts of the coming days that miss volunteers or wait for a substitute.</summary>
/// <param name="Days">How far ahead to look, 1 to 90; 7 by default.</param>
public sealed record ListShiftsNeedingAttentionQuery(int? Days) : IRequest<IReadOnlyList<ShiftAttentionDto>>;
