// <copyright file="AssociationPersonProtection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Protects and reveals the personal and health data of the people, which is never stored in clear.</summary>
public static class AssociationPersonProtection
{
    /// <summary>Protects an optional value.</summary>
    /// <param name="protector">The field protection.</param>
    /// <param name="value">The plain value.</param>
    /// <returns>The protected value, <see langword="null"/> when blank.</returns>
    public static string? Seal(this ISecretProtector protector, string? value)
    {
        ArgumentNullException.ThrowIfNull(protector);
        return string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value);
    }

    /// <summary>Recovers an optional value.</summary>
    /// <param name="protector">The field protection.</param>
    /// <param name="value">The protected value.</param>
    /// <returns>The plain value, <see langword="null"/> when there is none.</returns>
    public static string? Reveal(this ISecretProtector protector, string? value)
    {
        ArgumentNullException.ThrowIfNull(protector);
        return value is null ? null : protector.Unprotect(value);
    }

    /// <summary>Determines whether a person is a minor on a day.</summary>
    /// <param name="member">The person.</param>
    /// <param name="protector">The field protection.</param>
    /// <param name="today">The reference date.</param>
    /// <returns><see langword="true"/> when the birth date indicates an age under 18.</returns>
    public static bool IsMinor(this AssociationMember member, ISecretProtector protector, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(member);
        return AssociationMember.IsMinorBirthDate(protector.Reveal(member.BirthDateProtected), today);
    }
}
