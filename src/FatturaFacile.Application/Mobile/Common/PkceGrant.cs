// <copyright file="PkceGrant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// What an authorization code stands for: the verified account, its company and the challenge the client must answer.
/// </summary>
/// <param name="UserId">The account.</param>
/// <param name="TenantId">The company, when the account has one.</param>
/// <param name="Challenge">The S256 code challenge of the client.</param>
public sealed record PkceGrant(Guid UserId, Guid? TenantId, string Challenge);
