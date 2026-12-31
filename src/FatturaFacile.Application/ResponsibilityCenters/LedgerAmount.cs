// <copyright file="LedgerAmount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>A controlling ledger posting reduced to what the profit and loss reads.</summary>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="NatureType">The nature.</param>
/// <param name="Amount">The amount.</param>
public sealed record LedgerAmount(Guid? CostCenterId, string NatureType, decimal Amount);
