// <copyright file="ListOwnLeaveRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Leave;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Lists the own leave requests, the latest start first.</summary>
public sealed record ListOwnLeaveRequestsQuery : IRequest<IReadOnlyList<LeaveRequestDto>>;
