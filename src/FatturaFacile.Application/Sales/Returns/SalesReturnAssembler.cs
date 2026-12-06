// <copyright file="SalesReturnAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Builds the response of a sales return with its customer summary and its lines.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SalesReturnAssembler(IRepository<SalesReturnItem> items, IRepository<Contact> contacts, IMapper mapper)
{
    /// <summary>
    /// Loads the lines and the customer of a return and assembles its DTO.
    /// </summary>
    /// <param name="salesReturn">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return with its customer and lines.</returns>
    public Task<SalesReturnDto> AssembleAsync(SalesReturn salesReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(salesReturn);
        return AssembleCoreAsync(salesReturn, cancellationToken);
    }

    private async Task<SalesReturnDto> AssembleCoreAsync(SalesReturn salesReturn, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.SalesReturnId == salesReturn.Id, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(salesReturn.ContactId, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<SalesReturnItemDto> lines = [.. rows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id).Select(mapper.Map<SalesReturnItemDto>)];
        return mapper.Map<SalesReturnDto>(salesReturn) with
        {
            Contact = contact is null ? null : new SalesReturnContactDto(contact.Id, contact.DisplayName),
            Items = lines,
        };
    }
}
