// <copyright file="ScimStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The SCIM provisioning state of the tenant. The bearer token itself is never returned: only its hint.
/// </summary>
/// <param name="Configured">Whether an active token exists.</param>
/// <param name="TokenHint">The last characters of the active token.</param>
/// <param name="ExpiresAt">When the active token expires (UTC), if ever.</param>
/// <param name="LastUsedAt">When the active token was last used (UTC).</param>
/// <param name="CreatedAt">When the active token was issued (UTC).</param>
/// <param name="Sync">The provisioning activity.</param>
public sealed record ScimStatusDto(bool Configured, string? TokenHint, DateTime? ExpiresAt, DateTime? LastUsedAt, DateTime? CreatedAt, ScimSyncSummaryDto Sync);
