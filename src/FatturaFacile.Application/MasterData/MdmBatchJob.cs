// <copyright file="MdmBatchJob.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>A queued batch.</summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="CompanyId">The active company of the caller.</param>
/// <param name="Enrich">Whether to enrich.</param>
/// <param name="ScanDuplicates">Whether to scan.</param>
public sealed record MdmBatchJob(Guid TenantId, Guid? CompanyId, bool Enrich, bool ScanDuplicates);
