// <copyright file="TimeAuditContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>The content of an entry of the working time history that its hash covers.</summary>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The user the record belongs to.</param>
/// <param name="EntityType">The kind of record.</param>
/// <param name="EntityId">The record.</param>
/// <param name="Action">What happened.</param>
/// <param name="Before">The values before.</param>
/// <param name="After">The values after.</param>
/// <param name="ActorId">The user who acted.</param>
/// <param name="OccurredAt">The instant, in UTC and whole seconds.</param>
public sealed record TimeAuditContent(
    Guid TenantId,
    Guid? UserId,
    string EntityType,
    Guid? EntityId,
    string Action,
    IReadOnlyDictionary<string, object?>? Before,
    IReadOnlyDictionary<string, object?>? After,
    Guid? ActorId,
    DateTime OccurredAt);
