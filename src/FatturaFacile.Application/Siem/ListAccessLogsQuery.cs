// <copyright file="ListAccessLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Searches the access audit log.</summary>
/// <param name="From">The start.</param>
/// <param name="To">The end.</param>
/// <param name="EventType">The event.</param>
/// <param name="UserId">The account.</param>
/// <param name="IpAddress">The address.</param>
/// <param name="CountryCode">The country.</param>
/// <param name="ClientPlatform">The client kind.</param>
/// <param name="SysadminOnly">Only administrator actions.</param>
/// <param name="Anomaly">The anomaly.</param>
/// <param name="AnomaliesOnly">Only records with an anomaly.</param>
/// <param name="Paging">The page.</param>
public sealed record ListAccessLogsQuery(string? From, string? To, string? EventType, string? UserId, string? IpAddress, string? CountryCode, string? ClientPlatform, string? SysadminOnly, string? Anomaly, string? AnomaliesOnly, SiemPaging Paging) : IRequest<GridPagedResult<AccessLogDto>>;
