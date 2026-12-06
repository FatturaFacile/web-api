// <copyright file="TotpSetup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// The material an authenticator app needs to enrol a TOTP secret.
/// </summary>
/// <param name="Secret">The shared secret (Base32).</param>
/// <param name="OtpAuthUri">The "otpauth://totp" URI, usually rendered as a QR code.</param>
public sealed record TotpSetup(string Secret, string OtpAuthUri);
