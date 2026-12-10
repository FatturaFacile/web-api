// <copyright file="MobileAccessToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The bearer tokens issued to the mobile app.
/// </summary>
/// <param name="AccessToken">The access token.</param>
/// <param name="RefreshToken">The refresh token.</param>
/// <param name="ExpiresAt">When the access token expires.</param>
/// <param name="UserSessionId">The server-side session the tokens belong to.</param>
public sealed record MobileAccessToken(string AccessToken, string RefreshToken, DateTime ExpiresAt, Guid? UserSessionId);
