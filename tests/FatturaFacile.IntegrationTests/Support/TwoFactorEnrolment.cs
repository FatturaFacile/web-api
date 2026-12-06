// <copyright file="TwoFactorEnrolment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The result of enrolling an authenticator app.
/// </summary>
/// <param name="Secret">The Base32 shared secret.</param>
/// <param name="RecoveryCodes">The recovery codes issued on confirmation.</param>
public sealed record TwoFactorEnrolment(string Secret, IReadOnlyList<string> RecoveryCodes);
