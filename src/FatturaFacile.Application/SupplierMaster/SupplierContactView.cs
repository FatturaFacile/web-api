// <copyright file="SupplierContactView.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A contact of a supplier.</summary>
/// <param name="Id">The contact.</param>
/// <param name="ContactType">The type.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="JobTitle">The job title.</param>
/// <param name="IsPrimary">Whether it is the main one.</param>
public sealed record SupplierContactView(Guid Id, string ContactType, string Name, string? Email, string? Phone, string? JobTitle, bool IsPrimary);
