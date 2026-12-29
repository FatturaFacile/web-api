// <copyright file="AreaMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Member profile representation in the member area.
/// </summary>
/// <param name="Id">The member identifier.</param>
/// <param name="Status">The member status.</param>
/// <param name="FirstName">The contact first name.</param>
/// <param name="LastName">The contact last name.</param>
/// <param name="Email">The contact email.</param>
/// <param name="Phone">The contact phone.</param>
/// <param name="IsMinor">Whether the member is a minor.</param>
/// <param name="BirthDate">The birth date.</param>
/// <param name="BirthPlace">The birth place.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="Allergies">Allergies note.</param>
/// <param name="EmergencyContact">Emergency contact details.</param>
/// <param name="CustomFields">Custom field values.</param>
public sealed record AreaMemberDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("first_name")] string? FirstName,
    [property: JsonPropertyName("last_name")] string? LastName,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("is_minor")] bool IsMinor,
    [property: JsonPropertyName("birth_date")] string? BirthDate,
    [property: JsonPropertyName("birth_place")] string? BirthPlace,
    [property: JsonPropertyName("tax_code")] string? TaxCode,
    [property: JsonPropertyName("allergies")] string? Allergies,
    [property: JsonPropertyName("emergency_contact")] string? EmergencyContact,
    [property: JsonPropertyName("custom_fields")] IReadOnlyDictionary<string, object?> CustomFields)
{
    /// <summary>
    /// Projects an <see cref="AssociationMember"/> and its <see cref="Contact"/> into an <see cref="AreaMemberDto"/>.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <param name="contact">The linked contact, if loaded.</param>
    /// <param name="today">The reference date for minor calculation.</param>
    /// <param name="protector">The field protection.</param>
    /// <returns>The projected DTO.</returns>
    public static AreaMemberDto FromEntity(AssociationMember member, Contact? contact, DateOnly today, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(member);

        var customJson = protector.Reveal(member.CustomFieldsProtected);
        var customFields = string.IsNullOrWhiteSpace(customJson)
            ? FrozenDictionary<string, object?>.Empty
            : (IReadOnlyDictionary<string, object?>?)JsonSerializer.Deserialize<Dictionary<string, object?>>(customJson)
              ?? FrozenDictionary<string, object?>.Empty;

        return new AreaMemberDto(
            member.Id,
            member.Status,
            contact?.FirstName,
            contact?.LastName,
            contact?.Email,
            contact?.Phone,
            member.IsMinor(protector, today),
            protector.Reveal(member.BirthDateProtected),
            protector.Reveal(member.BirthPlaceProtected),
            protector.Reveal(member.TaxCodeProtected),
            protector.Reveal(member.AllergiesProtected),
            protector.Reveal(member.EmergencyContactProtected),
            customFields);
    }
}
