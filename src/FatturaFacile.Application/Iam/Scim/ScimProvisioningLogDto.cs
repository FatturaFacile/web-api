// <copyright file="ScimProvisioningLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// One entry of the SCIM provisioning log.
/// </summary>
/// <param name="Id">The entry identifier.</param>
/// <param name="Resource">The resource kind, "user" or "group".</param>
/// <param name="Operation">The operation: create, replace, patch or delete.</param>
/// <param name="Status">The outcome, "success" or "failure".</param>
/// <param name="ResourceId">The identifier of the resource.</param>
/// <param name="ResourceName">The display name of the resource.</param>
/// <param name="Error">The failure reason.</param>
/// <param name="OccurredAt">When the operation happened (UTC).</param>
public sealed record ScimProvisioningLogDto(Guid Id, string Resource, string Operation, string Status, string? ResourceId, string? ResourceName, string? Error, DateTime? OccurredAt);
