// <copyright file="CmmsReportAsset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>An asset as the reports see it.</summary>
/// <param name="Id">The asset.</param>
/// <param name="ParentId">The parent.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Level">The hierarchy level.</param>
/// <param name="OperationalStatus">The CMMS status.</param>
/// <param name="HoursPerDay">The scheduled hours per day.</param>
/// <param name="Chain">The ancestors followed by the asset.</param>
public sealed record CmmsReportAsset(Guid Id, Guid? ParentId, string Code, string Name, string Level, string OperationalStatus, decimal HoursPerDay, IReadOnlyList<Guid> Chain);
