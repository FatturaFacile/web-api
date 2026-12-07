// <copyright file="Us1099RecipientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// A 1099 recipient as the API returns it: the taxpayer identification number is never returned, only its last four digits.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ContactId">The linked contact, or <see langword="null"/>.</param>
/// <param name="Name">The name.</param>
/// <param name="BusinessName">The business name.</param>
/// <param name="TinType">The type of the taxpayer identification number.</param>
/// <param name="TinLast4">The last four digits of the taxpayer identification number.</param>
/// <param name="AddressLine">The address line.</param>
/// <param name="City">The city.</param>
/// <param name="State">The state code.</param>
/// <param name="Zip">The ZIP code.</param>
/// <param name="DefaultForm">The default form.</param>
/// <param name="IsExempt">Whether the recipient is exempt from reporting.</param>
/// <param name="W9ReceivedOn">The day the W-9 was received ("Y-m-d"), or <see langword="null"/>.</param>
public sealed record Us1099RecipientDto(
    Guid Id,
    Guid? ContactId,
    string Name,
    string? BusinessName,
    string TinType,
    string? TinLast4,
    string? AddressLine,
    string? City,
    string? State,
    string? Zip,
    string DefaultForm,
    bool IsExempt,
    string? W9ReceivedOn)
{
    /// <summary>
    /// Builds the DTO of a recipient.
    /// </summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>The DTO.</returns>
    public static Us1099RecipientDto From(Us1099Recipient recipient)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return new Us1099RecipientDto(
            recipient.Id,
            recipient.ContactId,
            recipient.Name,
            recipient.BusinessName,
            recipient.TinType,
            recipient.TinLast4,
            recipient.AddressLine,
            recipient.City,
            recipient.State,
            recipient.Zip,
            recipient.DefaultForm,
            recipient.IsExempt,
            recipient.W9ReceivedOn is { } day ? LedgerDateFormat.Day(day) : null);
    }
}
