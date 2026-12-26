// <copyright file="ListContactsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Handles <see cref="ListContactsQuery"/>: newest first unless the grid sorts differently.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="customFields">The custom field filters.</param>
public sealed class ListContactsQueryHandler(IRepository<Contact> contacts, IGridQuery gridQuery, IMapper mapper, CustomFieldListSearch customFields)
    : IRequestHandler<ListContactsQuery, GridResult<ContactDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ContactDto>> Handle(ListContactsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ContactDto>> HandleCoreAsync(ListContactsQuery request, CancellationToken cancellationToken)
    {
        var query = contacts.Query();
        var clientTypes = ContactTypes.ClientSide.ToArray();
        var supplierTypes = ContactTypes.SupplierSide.ToArray();

        if (request.Scope == ContactListScope.Clients)
        {
            query = query.Where(c => clientTypes.Contains(c.Type));
        }
        else if (request.Scope == ContactListScope.Suppliers)
        {
            query = query.Where(c => supplierTypes.Contains(c.Type));
        }

        if (!string.IsNullOrWhiteSpace(request.Type))
        {
            var type = request.Type.Trim();
            query = string.Equals(type, ContactTypes.Customer, StringComparison.Ordinal) || string.Equals(type, ContactTypes.Client, StringComparison.Ordinal)
                ? query.Where(c => clientTypes.Contains(c.Type))
                : query.Where(c => c.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(request.Country))
        {
            var country = request.Country.Trim().ToUpperInvariant();
            query = query.Where(c => c.Country == country);
        }

        var search = request.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(ContactListing.Matches(search.ToLowerInvariant()));
        }

        var ordered = await customFields.ApplyAsync(CustomFieldEntities.Customer, query.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id), request.CustomFields, cancellationToken).ConfigureAwait(false);
        return await gridQuery.ExecuteAsync(
            ordered,
            ContactListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<ContactDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
    }
}
