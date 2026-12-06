// <copyright file="ContactPersonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// A contact person as exposed by the API (Laravel "ContactPersonResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ContactId">The owning contact.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="JobTitle">The job title.</param>
/// <param name="Role">The role.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Phone">The phone number.</param>
/// <param name="Mobile">The mobile number.</param>
/// <param name="Language">The preferred language.</param>
/// <param name="IsPrimary">Whether this is the primary person of the contact.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">When the person was created.</param>
/// <param name="UpdatedAt">When the person was last updated.</param>
public sealed record ContactPersonDto(
    Guid Id,
    Guid ContactId,
    string? FirstName,
    string LastName,
    string? JobTitle,
    string Role,
    string? Email,
    string? Phone,
    string? Mobile,
    string? Language,
    bool IsPrimary,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
