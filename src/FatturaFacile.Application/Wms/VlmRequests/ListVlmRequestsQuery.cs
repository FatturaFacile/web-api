// <copyright file="ListVlmRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Lists the requests sent to the lifts ("GET /api/v1/wms/vlm/requests"), newest first.
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and grid values.</param>
/// <param name="VlmDeviceId">Only the requests of this lift.</param>
/// <param name="Status">Only the requests in this status.</param>
/// <param name="RequestType">Only the requests of this type.</param>
/// <param name="PickingTaskId">Only the requests of this pick task.</param>
public sealed record ListVlmRequestsQuery(GridRequest Grid, string? VlmDeviceId, string? Status, string? RequestType, string? PickingTaskId) : IQuery<GridResult<VlmRequestDto>>;
