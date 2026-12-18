// <copyright file="ListOwnLeaveTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Lists the leave types of the company by code, for the own leave requests.</summary>
public sealed record ListOwnLeaveTypesQuery : IRequest<IReadOnlyList<OwnLeaveTypeDto>>;
