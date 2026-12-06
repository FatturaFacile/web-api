// <copyright file="SubjectDossierAddressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// An address of the exported contact.
/// </summary>
/// <param name="Id">The address identifier.</param>
/// <param name="Type">The address type.</param>
/// <param name="Street">The street.</param>
/// <param name="HouseNumber">The house number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="StateCanton">The state or canton.</param>
/// <param name="Country">The country code.</param>
public sealed record SubjectDossierAddressDto(Guid Id, string Type, string Street, string? HouseNumber, string PostalCode, string City, string? StateCanton, string Country);
