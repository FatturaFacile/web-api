// <copyright file="ContactAddressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// A contact address as exposed by the API (Laravel "ContactAddressResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ContactId">The owning contact.</param>
/// <param name="Type">The purpose.</param>
/// <param name="Label">The label.</param>
/// <param name="RecipientName">The recipient name.</param>
/// <param name="IsDefault">Whether this is the default address of its type.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Street">The street.</param>
/// <param name="HouseNumber">The house number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="StateCanton">The state or canton.</param>
/// <param name="Country">The ISO 3166-1 alpha-2 country code.</param>
/// <param name="CreatedAt">When the address was created.</param>
/// <param name="UpdatedAt">When the address was last updated.</param>
public sealed record ContactAddressDto(
    Guid Id,
    Guid ContactId,
    string Type,
    string? Label,
    string? RecipientName,
    bool IsDefault,
    string? Notes,
    string Street,
    string? HouseNumber,
    string PostalCode,
    string City,
    string? StateCanton,
    string Country,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
