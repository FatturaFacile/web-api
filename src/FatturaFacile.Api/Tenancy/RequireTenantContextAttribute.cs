// <copyright file="RequireTenantContextAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Tenancy;

/// <summary>
/// Endpoint metadata: the request runs inside a resolved tenant context (Laravel "tenant" middleware group): active
/// tenant, membership, active company and branch scope.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class RequireTenantContextAttribute : Attribute;
