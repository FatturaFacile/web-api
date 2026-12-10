// <copyright file="PkceTokenDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Auth;

/// <summary>
/// The answer of the token exchange of the PKCE flow.
/// </summary>
/// <param name="AccessToken">The bearer access token.</param>
/// <param name="TokenType">The token type, always "Bearer".</param>
/// <param name="ExpiresAt">When the access token expires.</param>
/// <param name="RefreshToken">The refresh token, to renew the access token on "/auth/refresh".</param>
/// <param name="TenantId">The company the app works in.</param>
/// <param name="DeviceSessionId">The device session of the app.</param>
public sealed record PkceTokenDto(string AccessToken, string TokenType, DateTime ExpiresAt, string RefreshToken, Guid TenantId, Guid DeviceSessionId);
