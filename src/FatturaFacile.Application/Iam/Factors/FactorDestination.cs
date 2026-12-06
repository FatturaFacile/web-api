// <copyright file="FactorDestination.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Masks the destination of a one-time code before it is shown to the user.
/// </summary>
public static class FactorDestination
{
    /// <summary>
    /// Masks an e-mail address ("d***@example.com").
    /// </summary>
    /// <param name="email">The address.</param>
    /// <returns>The masked address.</returns>
    public static string MaskEmail(string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        var at = email.IndexOf('@', StringComparison.Ordinal);
        return at <= 0 ? "***" : email[0] + "***" + email[at..];
    }

    /// <summary>
    /// Masks a phone number (keeps the first three and the last two characters).
    /// </summary>
    /// <param name="phone">The number.</param>
    /// <returns>The masked number.</returns>
    public static string MaskPhone(string phone)
    {
        ArgumentNullException.ThrowIfNull(phone);
        return phone.Length <= 6 ? "***" : phone[..3] + new string('*', phone.Length - 5) + phone[^2..];
    }

    /// <summary>
    /// Masks the destination of a method for an account.
    /// </summary>
    /// <param name="profile">The account.</param>
    /// <param name="method">The method.</param>
    /// <returns>The masked destination, or <see langword="null"/> when the method has none.</returns>
    public static string? Of(FactorProfile profile, string method)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return method switch
        {
            FactorMethods.Email => MaskEmail(profile.Email),
            FactorMethods.Sms => profile.SmsPhone is null ? null : MaskPhone(profile.SmsPhone),
            _ => null,
        };
    }
}
