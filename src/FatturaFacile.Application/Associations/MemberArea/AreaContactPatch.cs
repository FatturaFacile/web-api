// <copyright file="AreaContactPatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Encapsulates optional contact channel and address updates from the member area.
/// </summary>
/// <param name="Email">Optional email address.</param>
/// <param name="HasEmail">Whether email was provided.</param>
/// <param name="Phone">Optional phone number.</param>
/// <param name="HasPhone">Whether phone was provided.</param>
/// <param name="Address">Optional structured address.</param>
public sealed record AreaContactPatch(
    string? Email,
    bool HasEmail,
    string? Phone,
    bool HasPhone,
    AreaAddressInput? Address);
