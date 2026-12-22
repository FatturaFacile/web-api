// <copyright file="PortalCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer identity summary exposed in portal access and authentication responses.
/// </summary>
/// <param name="Id">The contact identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The email address.</param>
public sealed record PortalCustomerDto(Guid Id, string Name, string? Email);
