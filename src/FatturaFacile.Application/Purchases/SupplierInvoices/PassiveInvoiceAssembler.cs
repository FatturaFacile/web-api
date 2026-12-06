// <copyright file="PassiveInvoiceAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Builds the <see cref="PassiveInvoiceDto"/> of a received document with the name of its supplier (Laravel appends
/// "supplier_name" after loading the "supplier" relation).
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PassiveInvoiceAssembler(IRepository<Contact> contacts, IMapper mapper)
{
    /// <summary>
    /// Gets the name of a supplier: the company name, else the first and last name, else <see langword="null"/>.
    /// </summary>
    /// <param name="supplier">The contact, or <see langword="null"/> when it is not visible.</param>
    /// <returns>The name, or <see langword="null"/>.</returns>
    public static string? NameOf(Contact? supplier) => string.IsNullOrWhiteSpace(supplier?.DisplayName) ? null : supplier.DisplayName;

    /// <summary>
    /// Loads the supplier of a document and assembles its DTO.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document with the supplier name.</returns>
    public Task<PassiveInvoiceDto> AssembleAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return AssembleCoreAsync(invoice, cancellationToken);
    }

    private async Task<PassiveInvoiceDto> AssembleCoreAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        var supplier = await contacts.GetByIdAsync(invoice.SupplierId, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PassiveInvoiceDto>(invoice) with { SupplierName = NameOf(supplier) };
    }
}
