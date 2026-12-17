// <copyright file="CmmsReportFailure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>A corrective failure of an asset.</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="Times">The times of the failure.</param>
/// <param name="DowntimeMinutes">The whole downtime of the order.</param>
/// <param name="Cause">The root cause, else the failure mode.</param>
public sealed record CmmsReportFailure(Guid AssetId, CmmsFailure Times, int DowntimeMinutes, string Cause);
