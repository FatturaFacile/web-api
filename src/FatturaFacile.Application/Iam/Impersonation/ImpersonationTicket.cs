// <copyright file="ImpersonationTicket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>What an impersonation access token carries.</summary>
/// <param name="UserId">The impersonated account.</param>
/// <param name="ActorId">The owner acting.</param>
/// <param name="TenantId">The only company the token works in.</param>
/// <param name="SessionId">The server-side session.</param>
/// <param name="ExpiresAt">The end (UTC).</param>
public sealed record ImpersonationTicket(Guid UserId, Guid ActorId, Guid TenantId, Guid SessionId, DateTime ExpiresAt);
