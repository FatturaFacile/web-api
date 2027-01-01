// <copyright file="GetAccessLimitsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Admin;
using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Reads the plan of the current company and how much of it is used.
/// </summary>
public sealed record GetAccessLimitsQuery : IRequest<TenantPlanDto>;
