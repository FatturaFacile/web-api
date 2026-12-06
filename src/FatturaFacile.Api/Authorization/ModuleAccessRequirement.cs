// <copyright file="ModuleAccessRequirement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace FatturaFacile.Api.Authorization;

/// <summary>
/// Authorization requirement of the hybrid RBAC module gate (Laravel "module.access:{module},{access}").
/// </summary>
/// <param name="Module">The module key (for example "multi_branch").</param>
/// <param name="Access">The requested access level.</param>
public sealed record ModuleAccessRequirement(string Module, ModuleAccessLevel Access) : IAuthorizationRequirement;
