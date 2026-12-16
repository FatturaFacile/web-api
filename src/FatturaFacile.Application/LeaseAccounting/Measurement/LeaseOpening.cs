// <copyright file="LeaseOpening.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Measurement;

/// <summary>The figures a schedule starts from.</summary>
/// <param name="Commencement">The commencement date of the lease.</param>
/// <param name="AnnualRatePercent">The discount rate.</param>
/// <param name="Liability">The liability at the first period.</param>
/// <param name="RightOfUse">The right-of-use asset at the first period.</param>
/// <param name="DepreciationMonths">The months over which the asset is depreciated.</param>
public sealed record LeaseOpening(DateOnly Commencement, decimal AnnualRatePercent, decimal Liability, decimal RightOfUse, int DepreciationMonths);
