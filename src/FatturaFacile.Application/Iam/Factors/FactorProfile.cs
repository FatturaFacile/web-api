// <copyright file="FactorProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// The second factor facts of an account, read by the challenge and enrolment handlers.
/// </summary>
public sealed record FactorProfile
{
    /// <summary>Gets the account identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the e-mail address.</summary>
    public required string Email { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the locale of the account.</summary>
    public required string Locale { get; init; }

    /// <summary>Gets a value indicating whether the account is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether the e-mail address was verified.</summary>
    public bool EmailConfirmed { get; init; }

    /// <summary>Gets a value indicating whether the sign-in is locked out at the moment.</summary>
    public bool IsLockedOut { get; init; }

    /// <summary>Gets a value indicating whether an authenticator app is enrolled.</summary>
    public bool TotpEnabled { get; init; }

    /// <summary>Gets a value indicating whether the e-mail factor is confirmed.</summary>
    public bool EmailFactorEnabled { get; init; }

    /// <summary>Gets the SMS phone number (confirmed or pending), when any.</summary>
    public string? SmsPhone { get; init; }

    /// <summary>Gets a value indicating whether the SMS factor is confirmed.</summary>
    public bool SmsFactorEnabled { get; init; }

    /// <summary>Gets the tenant the account prefers.</summary>
    public Guid? PreferredTenantId { get; init; }

    /// <summary>
    /// Lists the enrolled and confirmed methods.
    /// </summary>
    /// <returns>The method names.</returns>
    public IReadOnlyList<string> EnrolledMethods()
    {
        List<string> methods = [];
        if (TotpEnabled)
        {
            methods.Add(FactorMethods.Totp);
        }

        if (EmailFactorEnabled)
        {
            methods.Add(FactorMethods.Email);
        }

        if (SmsFactorEnabled)
        {
            methods.Add(FactorMethods.Sms);
        }

        return methods;
    }

    /// <summary>
    /// Determines whether a method is enrolled and confirmed.
    /// </summary>
    /// <param name="method">The method name.</param>
    /// <returns><see langword="true"/> when the method is enabled.</returns>
    public bool Has(string method) => EnrolledMethods().Contains(method, StringComparer.Ordinal);
}
