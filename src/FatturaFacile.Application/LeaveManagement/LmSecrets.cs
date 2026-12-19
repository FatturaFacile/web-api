// <copyright file="LmSecrets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Protects the health identifiers, the notes and the reasons of the leave requests at rest.</summary>
/// <param name="protector">The secret protector.</param>
public sealed class LmSecrets(ISecretProtector protector)
{
    /// <summary>Protects a value.</summary>
    /// <param name="value">The value, or null.</param>
    /// <returns>The protected value, or null for a blank value.</returns>
    public string? Protect(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value);

    /// <summary>Recovers a protected value.</summary>
    /// <param name="stored">The stored value, or null.</param>
    /// <returns>The value, or null when nothing is stored.</returns>
    public string? Reveal(string? stored) => string.IsNullOrEmpty(stored) ? null : protector.Unprotect(stored);
}
