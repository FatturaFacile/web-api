// <copyright file="RecruitingEmail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Mail;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Checks the e-mail addresses of the candidates.</summary>
public static class RecruitingEmail
{
    /// <summary>Tells whether a text is a plain e-mail address.</summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when the text is an address.</returns>
    public static bool IsValid(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MailAddress.TryCreate(value, out var address) && string.Equals(address.Address, value, StringComparison.Ordinal) && address.Host.Contains('.', StringComparison.Ordinal);
    }
}
