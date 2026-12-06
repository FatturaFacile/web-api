// <copyright file="PurchaseSupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Purchases;

/// <summary>
/// The summary of a supplier shown on a purchasing document: its identifier and display name.
/// </summary>
/// <param name="Id">The supplier contact.</param>
/// <param name="Name">The company name, or the first and last name.</param>
public sealed record PurchaseSupplierDto(Guid Id, string Name)
{
    /// <summary>
    /// Creates the summary of a supplier.
    /// </summary>
    /// <param name="contact">The contact, or <see langword="null"/> when it is not visible.</param>
    /// <returns>The summary, or <see langword="null"/>.</returns>
    public static PurchaseSupplierDto? From(Contact? contact) => contact is null ? null : new PurchaseSupplierDto(contact.Id, contact.DisplayName);
}
