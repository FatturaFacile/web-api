// <copyright file="ListDeliveryNotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Handles <see cref="ListDeliveryNotesQuery"/>: the rows carry the contact summary but no lines.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="customFields">The custom field filters.</param>
public sealed class ListDeliveryNotesQueryHandler(
    IRepository<DeliveryNote> notes,
    IRepository<Contact> contacts,
    IGridQuery gridQuery,
    IMapper mapper,
    CustomFieldListSearch customFields)
    : IRequestHandler<ListDeliveryNotesQuery, GridResult<DeliveryNoteDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DeliveryNoteDto>> Handle(ListDeliveryNotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DeliveryNoteDto>> HandleCoreAsync(ListDeliveryNotesQuery request, CancellationToken cancellationToken)
    {
        var query = notes.Query();
        if (request.Billable)
        {
            query = query.Where(n => n.Status != DeliveryNoteStatus.Draft && n.Status != DeliveryNoteStatus.Invoiced);
        }

        var ordered = await customFields.ApplyAsync(CustomFieldEntities.DeliveryNote, query.OrderByDescending(n => n.Date).ThenByDescending(n => n.CreatedAt).ThenBy(n => n.Id), request.CustomFields, cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(
            ordered,
            DeliveryNoteListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<DeliveryNoteDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var contactIds = page.Items.Select(n => n.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, DeliveryNoteAssembler.Summarize);
        return result.Map(note => note with { Contact = names.GetValueOrDefault(note.ContactId) });
    }
}
