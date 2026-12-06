// <copyright file="TwoFactorChallenge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// A pending second factor challenge opened by a successful password check.
/// </summary>
/// <param name="UserId">The account that must answer.</param>
/// <param name="TenantId">The tenant whose policy applies.</param>
/// <param name="Methods">The methods the account may answer with.</param>
/// <param name="UseCookies">Whether the final sign-in issues the session cookie instead of bearer tokens.</param>
/// <param name="ExpiresAt">When the challenge stops being valid.</param>
public sealed record TwoFactorChallenge(Guid UserId, Guid? TenantId, IReadOnlyList<string> Methods, bool UseCookies, DateTime ExpiresAt);
