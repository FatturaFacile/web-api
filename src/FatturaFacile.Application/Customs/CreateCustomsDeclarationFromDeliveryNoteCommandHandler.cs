// <copyright file="CreateCustomsDeclarationFromDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>
/// Handles <see cref="CreateCustomsDeclarationFromDeliveryNoteCommand"/>: the consignee and the lines of the note, with
/// the CN8 code of the INTRASTAT profile of each product as tariff number. The user completes masses and customs codes.
/// </summary>
/// <param name="store">The declarations.</param>
/// <param name="declarations">The declarations, to add one.</param>
/// <param name="notes">The delivery notes.</param>
/// <param name="noteItems">The lines of the delivery notes.</param>
/// <param name="profiles">The INTRASTAT profiles of the products.</param>
/// <param name="numbering">The numbering of the declarations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCustomsDeclarationFromDeliveryNoteCommandHandler(
    CustomsDeclarationStore store,
    IRepository<CustomsDeclaration> declarations,
    IRepository<DeliveryNote> notes,
    IRepository<DeliveryNoteItem> noteItems,
    IRepository<IntrastatProductProfile> profiles,
    CustomsDeclarationNumbering numbering,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCustomsDeclarationFromDeliveryNoteCommand, CustomsDeclarationDto>
{
    private const int DescriptionMax = 280;
    private const int ReferenceMax = 35;
    private const int CommodityCodeMax = 10;

    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(CreateCustomsDeclarationFromDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Limit(string value, int max) => value.Length <= max ? value : value[..max];

    private async Task<CustomsDeclarationDto> HandleCoreAsync(CreateCustomsDeclarationFromDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        var noteId = request.DeliveryNoteId.Value!.Value;
        var note = await notes.GetByIdAsync(noteId, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.InvalidReference("delivery_note_id");
        var shipped = (await noteItems.ListAsync(i => i.DeliveryNoteId == noteId, cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Position)
            .ThenBy(i => i.Id)
            .ToList();
        var productIds = shipped.Select(i => i.ProductId).OfType<Guid>().Distinct().ToList();
        var codes = (await profiles.ListAsync(p => productIds.Contains(p.ProductId), cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.ProductId)
            .ToDictionary(g => g.Key, g => g.MinBy(p => p.Id)!.Cn8Code);

        var declaration = new CustomsDeclaration
        {
            DeclarationType = request.DeclarationType.Value!,
            DeliveryNoteId = note.Id,
            ConsigneeContactId = note.ContactId,
            TraderReference = Limit(note.DdtNumber, ReferenceMax),
            TraderDeclarationNumber = await numbering.NextAsync(cancellationToken).ConfigureAwait(false),
        };
        await declarations.AddAsync(declaration, cancellationToken).ConfigureAwait(false);

        var replacements = shipped.ConvertAll(i => new CustomsDeclarationItem
        {
            ProductId = i.ProductId,
            Description = Limit(i.Description, DescriptionMax),
            CommodityCode = Limit(i.ProductId is { } product ? codes.GetValueOrDefault(product) ?? string.Empty : string.Empty, CommodityCodeMax),
        });
        var lines = await store.ReplaceItemsAsync(declaration.Id, replacements, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration, lines);
    }
}
