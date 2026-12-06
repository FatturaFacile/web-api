// <copyright file="GetSecurityPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Gets the security policy of the active tenant (the defaults when it never saved one).
/// </summary>
public sealed record GetSecurityPolicyQuery : IQuery<SecurityPolicyDto>;
