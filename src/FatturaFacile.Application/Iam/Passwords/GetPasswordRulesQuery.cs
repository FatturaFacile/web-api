// <copyright file="GetPasswordRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Gets the public password rules of a tenant (sign-up and reset screens); the default rules without a tenant.
/// </summary>
/// <param name="TenantId">The tenant, or <see langword="null"/>.</param>
public sealed record GetPasswordRulesQuery(Guid? TenantId) : IQuery<PasswordPolicyDto>;
