// <copyright file="ScimSyncSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The provisioning activity of the tenant.
/// </summary>
/// <param name="Total">The number of logged operations.</param>
/// <param name="Success">The number of successful operations.</param>
/// <param name="Failure">The number of failed operations.</param>
/// <param name="LastSyncAt">When the last operation happened (UTC).</param>
public sealed record ScimSyncSummaryDto(int Total, int Success, int Failure, DateTime? LastSyncAt);
