// <copyright file="DeliveryNoteLineStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Reads and writes the lines of a delivery note.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class DeliveryNoteLineStore(IRepository<DeliveryNoteItem> items, ITenantProvider tenants)
{
    /// <summary>
    /// Lists the lines of a note in the order they were written.
    /// </summary>
    /// <param name="noteId">The delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<DeliveryNoteItem>> ListAsync(Guid noteId, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.DeliveryNoteId == noteId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(i => i.Position).ThenBy(i => i.Id)];
    }

    /// <summary>
    /// Writes the lines of a new note; nothing is saved.
    /// </summary>
    /// <param name="note">The tracked note.</param>
    /// <param name="inputs">The lines to write, in order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are tracked for insertion.</returns>
    public Task AddAsync(DeliveryNote note, IReadOnlyList<DeliveryNoteLineInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        ArgumentNullException.ThrowIfNull(inputs);
        return AddCoreAsync(note, inputs, cancellationToken);
    }

    private async Task AddCoreAsync(DeliveryNote note, IReadOnlyList<DeliveryNoteLineInput> inputs, CancellationToken cancellationToken)
    {
        var tenant = note.TenantId ?? tenants.TenantId;
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var item = new DeliveryNoteItem(note.Id, input.Description, input.Quantity, input.UnitPrice, input.TaxRate);
            item.AssignTenant(tenant);
            item.SetReferences(input.SalesOrderItemId, input.ProductId);
            item.SetUom(input.Uom);
            item.SetPosition(index);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }
    }
}
