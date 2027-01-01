// <copyright file="CrmRecalculatedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>The outcome of a recalculation.</summary>
/// <param name="Recalculated">The leads scored.</param>
public sealed record CrmRecalculatedDto(int Recalculated);
