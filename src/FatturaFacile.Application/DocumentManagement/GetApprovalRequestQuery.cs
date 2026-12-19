// <copyright file="GetApprovalRequestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Shows an approval request with its current step and the decisions taken so far.</summary>
/// <param name="Id">The request.</param>
public sealed record GetApprovalRequestQuery(Guid Id) : IRequest<DmsApprovalRequestDto>;
