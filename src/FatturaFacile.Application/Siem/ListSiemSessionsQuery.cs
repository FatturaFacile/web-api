// <copyright file="ListSiemSessionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Lists sessions.</summary>
/// <param name="MineOnly">Only the own sessions.</param>
/// <param name="UserId">The account.</param>
/// <param name="ClientPlatform">The client kind.</param>
/// <param name="IpAddress">The address.</param>
/// <param name="Status">"active" (default), "revoked" or "all".</param>
/// <param name="Paging">The page.</param>
public sealed record ListSiemSessionsQuery(bool MineOnly, string? UserId, string? ClientPlatform, string? IpAddress, string? Status, SiemPaging Paging) : IRequest<GridPagedResult<SiemSessionDto>>;
