// <copyright file="RecordItalianVatGoodsMovementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// Handles <see cref="RecordItalianVatGoodsMovementCommand"/> (Laravel "ThirdPartyGoodsService::record").
/// </summary>
/// <param name="sections">The sectional provider.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="movements">The movement repository.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RecordItalianVatGoodsMovementCommandHandler(
    ItalianVatSectionProvider sections,
    IRepository<Contact> contacts,
    IRepository<ItalianVatGoodsMovement> movements,
    ItalianVatNumbering numbering,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<RecordItalianVatGoodsMovementCommand, ItalianVatGoodsMovementDto>
{
    private const string DefaultUnit = "pz";

    /// <inheritdoc/>
    public Task<ItalianVatGoodsMovementDto> Handle(RecordItalianVatGoodsMovementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatGoodsMovementDto> HandleCoreAsync(RecordItalianVatGoodsMovementCommand command, CancellationToken cancellationToken)
    {
        var contactId = command.ContactId!.Value;
        if (!await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw ItalianVatRefusals.Refuse("contact_id", "The selected contact id is invalid.");
        }

        var section = await sections.ResolveAsync(command.SectionId, ItalianVatVocabulary.ThirdPartyGoods, cancellationToken).ConfigureAwait(false);

        // The reservation locks the sectional, so the balance below cannot change under a concurrent movement of the sectional.
        var protocol = await numbering.ReserveAsync(section, command.MovementDate!.Value, cancellationToken).ConfigureAwait(false);
        var type = command.MovementType!;
        var description = command.Description!;
        var unit = command.Unit ?? DefaultUnit;
        var quantity = command.Quantity!.Value;
        if (ItalianVatGoodsStock.SignOf(type) < 0m)
        {
            var history = await movements.ListAsync(
                m => m.ContactId == contactId && m.Description == description && m.Unit == unit,
                cancellationToken).ConfigureAwait(false);
            var held = history.Sum(m => ItalianVatGoodsStock.SignOf(m.MovementType) * m.Quantity);
            if (quantity > held)
            {
                throw ItalianVatRefusals.GoodsInsufficient(held, quantity);
            }
        }

        var details = new ItalianVatGoodsDetails(
            type,
            contactId,
            description,
            Math.Round(quantity, 3, MidpointRounding.AwayFromZero),
            ItalianVatMoney.Round2(command.Value ?? 0m),
            unit,
            command.DocumentNumber,
            command.DocumentDate,
            command.Notes);
        var movement = new ItalianVatGoodsMovement(protocol, details);
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItalianVatGoodsMovementDto>(movement);
    }
}
