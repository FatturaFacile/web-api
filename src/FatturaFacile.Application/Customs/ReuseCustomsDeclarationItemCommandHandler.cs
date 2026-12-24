// <copyright file="ReuseCustomsDeclarationItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="ReuseCustomsDeclarationItemCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="items">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReuseCustomsDeclarationItemCommandHandler(CustomsDeclarationStore store, IRepository<CustomsDeclarationItem> items, IUnitOfWork unitOfWork)
    : IRequestHandler<ReuseCustomsDeclarationItemCommand, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(ReuseCustomsDeclarationItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDeclarationDto> HandleCoreAsync(ReuseCustomsDeclarationItemCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var source = await items.GetByIdAsync(request.ItemId, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.ItemNotFound();
        var lines = (await store.ItemsAsync(declaration.Id, cancellationToken).ConfigureAwait(false)).ToList();
        var copy = new CustomsDeclarationItem
        {
            DeclarationId = declaration.Id,
            LineNumber = lines.Count == 0 ? 1 : lines.Max(i => i.LineNumber) + 1,
            ProductId = source.ProductId,
            TraderItemId = source.TraderItemId,
            Description = source.Description,
            CommodityCode = source.CommodityCode,
            StatisticalCode = source.StatisticalCode,
            PermitObligation = source.PermitObligation,
            NonCustomsLawObligation = source.NonCustomsLawObligation,
            CustomsClearanceType = source.CustomsClearanceType,
            CommercialGood = source.CommercialGood,
            VatCode = source.VatCode,
            DutyRate = source.DutyRate,
            OriginCountry = source.OriginCountry,
            Preference = source.Preference,
            PackagingType = source.PackagingType,
        };
        await store.AddItemAsync(copy, cancellationToken).ConfigureAwait(false);
        lines.Add(copy);
        declaration.Status = CustomsDeclarationStatuses.Draft;
        CustomsDeclarationStore.ApplyTotals(declaration, lines);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration, lines);
    }
}
