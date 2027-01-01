// <copyright file="SupplierActivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An activity log entry.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="ActorType">The actor kind.</param>
/// <param name="ActorId">The actor.</param>
/// <param name="Action">The action.</param>
/// <param name="SubjectType">The subject kind.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="IpAddress">The address.</param>
/// <param name="UserAgent">The agent.</param>
/// <param name="CreatedAt">The time.</param>
public sealed record SupplierActivityDto(Guid Id, Guid SupplierId, string ActorType, Guid? ActorId, string Action, string? SubjectType, Guid? SubjectId, string? IpAddress, string? UserAgent, DateTime? CreatedAt);
