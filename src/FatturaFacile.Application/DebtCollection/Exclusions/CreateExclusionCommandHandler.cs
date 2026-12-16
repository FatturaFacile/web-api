// <copyright file="CreateExclusionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Handles <see cref="CreateExclusionCommand"/>.</summary>
/// <param name="exclusions">The exclusions.</param>
/// <param name="contacts">The customers.</param>
/// <param name="items">The open items.</param>
/// <param name="history">The history.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="reader">The exclusion reader.</param>
public sealed class CreateExclusionCommandHandler(
    IRepository<DunningExclusion> exclusions,
    IRepository<Contact> contacts,
    IRepository<ReceivableOpenItem> items,
    DunningHistory history,
    IUnitOfWork unitOfWork,
    ExclusionReader reader)
    : IRequestHandler<CreateExclusionCommand, ExclusionDto>
{
    /// <inheritdoc/>
    public Task<ExclusionDto> Handle(CreateExclusionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExclusionDto> HandleCoreAsync(CreateExclusionCommand request, CancellationToken cancellationToken)
    {
        var customerId = request.CustomerId.Value!.Value;
        if (await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw DebtCollectionErrors.CustomerNotFound();
        }

        var itemId = request.ReceivableItemId.Value;
        if (itemId is { } wanted && !await items.AnyAsync(i => i.Id == wanted && i.CustomerId == customerId, cancellationToken).ConfigureAwait(false))
        {
            throw DebtCollectionErrors.ReceivableNotFound();
        }

        var exclusion = new DunningExclusion
        {
            CustomerId = customerId,
            ReceivableItemId = itemId,
            Type = request.Type.Value!,
            Reason = request.Reason.Value!,
            Notes = request.Notes.Value,
        };
        await exclusions.AddAsync(exclusion, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = exclusion.Type, ["reason"] = exclusion.Reason, ["item_id"] = itemId };
        await history
            .RecordAsync(new DunningHistoryEntry(customerId, "exclusion_created", "exclusion", exclusion.Id, Level: null, Amount: null, Currency: null, details), cancellationToken)
            .ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(exclusion, cancellationToken).ConfigureAwait(false);
    }
}
