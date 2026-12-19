// <copyright file="ListApprovalRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the approval requests, newest first, leaving out those on documents the role cannot see.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep.</param>
/// <param name="DocumentId">The document to keep.</param>
/// <param name="AwaitingMe">As sent ("1", "0", "true" or "false"): keeps the pending requests whose current step the caller decides.</param>
public sealed record ListApprovalRequestsQuery(GridRequest Grid, string? Status, Guid? DocumentId, string? AwaitingMe)
    : IRequest<GridResult<DmsApprovalRequestDto>>;
