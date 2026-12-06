// <copyright file="CheckPasswordPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Evaluates a candidate password against the rules of a tenant without storing it.
/// </summary>
/// <param name="Password">The candidate; may be empty.</param>
/// <param name="TenantId">The tenant whose rules apply, or <see langword="null"/> for the defaults.</param>
/// <param name="Email">The e-mail address of the user, accepted for parity with the Laravel contract.</param>
public sealed record CheckPasswordPolicyQuery(string? Password, Guid? TenantId, string? Email) : IQuery<PasswordCheck>;
