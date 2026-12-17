// <copyright file="InspectionSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>The counts of the results of an inspection.</summary>
/// <param name="Total">The characteristics.</param>
/// <param name="Recorded">Those with an outcome.</param>
/// <param name="Failed">The failed ones.</param>
/// <param name="NearLimit">Those close to a limit.</param>
public sealed record InspectionSummaryDto(int Total, int Recorded, int Failed, int NearLimit);
