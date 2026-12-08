// <copyright file="EbillCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// The eBill data of a customer.
/// </summary>
/// <param name="Id">The customer.</param>
/// <param name="EbillRecipientId">The participant id.</param>
/// <param name="EbillStatus">The enrollment status.</param>
/// <param name="EbillChannelType">The channel.</param>
/// <param name="EbillVerifiedAt">When the directory was asked.</param>
/// <param name="EbillOptInPreferred">Whether the customer prefers eBill.</param>
public sealed record EbillCustomerDto(
    Guid Id,
    string? EbillRecipientId,
    string EbillStatus,
    string? EbillChannelType,
    DateTime? EbillVerifiedAt,
    bool EbillOptInPreferred)
{
    /// <summary>
    /// Presents a contact.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The representation.</returns>
    public static EbillCustomerDto From(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return new EbillCustomerDto(
            contact.Id,
            contact.EbillRecipientId,
            contact.EbillStatus,
            contact.EbillChannelType,
            contact.EbillVerifiedAt,
            contact.EbillOptInPreferred);
    }
}
