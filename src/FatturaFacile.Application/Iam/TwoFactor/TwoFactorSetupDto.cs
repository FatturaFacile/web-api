// <copyright file="TwoFactorSetupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// The authenticator enrolment started by the user.
/// </summary>
/// <param name="Secret">The shared secret (Base32).</param>
/// <param name="OtpauthUrl">The "otpauth://totp" URL to render as a QR code.</param>
public sealed record TwoFactorSetupDto(string Secret, string OtpauthUrl);
