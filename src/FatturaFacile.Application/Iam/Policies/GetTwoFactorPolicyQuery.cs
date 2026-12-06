// <copyright file="GetTwoFactorPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Gets the second factor requirement of the active tenant.
/// </summary>
public sealed record GetTwoFactorPolicyQuery : IQuery<TwoFactorPolicyDto>;
