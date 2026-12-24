// <copyright file="SaveCustomsDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>
/// Handles <see cref="SaveCustomsDeclarationCommand"/>: a changed declaration goes back to draft, and its totals are
/// always the sum of its lines.
/// </summary>
/// <param name="store">The declarations.</param>
/// <param name="declarations">The declarations, to add one.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="notes">The delivery notes.</param>
/// <param name="products">The products.</param>
/// <param name="dossiers">The forwarding dossiers.</param>
/// <param name="numbering">The numbering of the declarations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCustomsDeclarationCommandHandler(
    CustomsDeclarationStore store,
    IRepository<CustomsDeclaration> declarations,
    IRepository<Contact> contacts,
    IRepository<DeliveryNote> notes,
    IRepository<CatalogProduct> products,
    IRepository<CustomsDossier> dossiers,
    CustomsDeclarationNumbering numbering,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCustomsDeclarationCommand, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(SaveCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CustomsDeclaration target, SaveCustomsDeclarationCommand request)
    {
        target.TraderReference = request.TraderReference.Or(target.TraderReference);
        target.DossierId = request.DossierId.Or(target.DossierId);
        target.DeliveryNoteId = request.DeliveryNoteId.Or(target.DeliveryNoteId);
        target.ConsignorContactId = request.ConsignorContactId.Or(target.ConsignorContactId);
        target.ConsigneeContactId = request.ConsigneeContactId.Or(target.ConsigneeContactId);
        target.ImporterContactId = request.ImporterContactId.Or(target.ImporterContactId);
        target.ClearanceLocation = request.ClearanceLocation.Or(target.ClearanceLocation);
        target.DeclarationTime = request.DeclarationTime.Or(target.DeclarationTime);
        target.DeclarationKind = request.DeclarationKind.Or(target.DeclarationKind);
        target.Language = request.Language.Or(target.Language) ?? target.Language;
        target.CustomsOfficeNumber = request.CustomsOfficeNumber.Or(target.CustomsOfficeNumber);
        target.DispatchCountry = request.DispatchCountry.Or(target.DispatchCountry);
        target.DestinationCountry = request.DestinationCountry.Or(target.DestinationCountry);
        target.TransportMode = request.TransportMode.Or(target.TransportMode);
        target.TransportationType = request.TransportationType.Or(target.TransportationType);
        target.TransportationCountry = request.TransportationCountry.Or(target.TransportationCountry);
        target.TransportationNumber = request.TransportationNumber.Or(target.TransportationNumber);
        target.TransportInContainer = request.TransportInContainer.Or(target.TransportInContainer) ?? target.TransportInContainer;
        if (request.ContainerNumbers.HasValue)
        {
            target.ContainerNumbers = CustomsJson.Write(request.ContainerNumbers.Value);
        }

        target.Incoterms = request.Incoterms.Or(target.Incoterms);
        target.InvoiceCurrencyType = request.InvoiceCurrencyType.Or(target.InvoiceCurrencyType);
        target.DeclaredOn = request.DeclaredOn.Or(target.DeclaredOn);
        target.CustomsRegime = request.CustomsRegime.Or(target.CustomsRegime) ?? target.CustomsRegime;
        target.TransitDocumentType = request.TransitDocumentType.Or(target.TransitDocumentType) ?? target.TransitDocumentType;
        target.TransitGuaranteeReference = request.TransitGuaranteeReference.Or(target.TransitGuaranteeReference);
        target.TransitDepartureOffice = request.TransitDepartureOffice.Or(target.TransitDepartureOffice);
        target.TransitDestinationOffice = request.TransitDestinationOffice.Or(target.TransitDestinationOffice);
        target.TransitDeadlineOn = request.TransitDeadlineOn.Or(target.TransitDeadlineOn);
        target.BorderCrossing = request.BorderCrossing.Or(target.BorderCrossing);
    }

    private static CustomsDeclarationItem Line(CustomsDeclarationItemInput input) => new()
    {
        ProductId = input.ProductId,
        TraderItemId = input.TraderItemId,
        Description = input.Description ?? string.Empty,
        CommodityCode = input.CommodityCode ?? string.Empty,
        StatisticalCode = input.StatisticalCode,
        GrossMass = input.GrossMass ?? 0m,
        NetMass = input.NetMass ?? 0m,
        AdditionalUnit = input.AdditionalUnit,
        PermitObligation = input.PermitObligation,
        NonCustomsLawObligation = input.NonCustomsLawObligation,
        IsRepair = input.IsRepair ?? false,
        CustomsClearanceType = input.CustomsClearanceType,
        CommercialGood = input.CommercialGood,
        StatisticalValue = input.StatisticalValue ?? 0m,
        VatValue = input.VatValue,
        VatCode = input.VatCode,
        DutyRate = input.DutyRate,
        OriginCountry = input.OriginCountry,
        Preference = input.Preference ?? false,
        PackagingType = input.PackagingType,
        PackageQuantity = input.PackageQuantity ?? 0,
        PackagingReference = input.PackagingReference,
        ProducedDocuments = CustomsJson.Write(input.ProducedDocuments),
    };

    private async Task<CustomsDeclarationDto> HandleCoreAsync(SaveCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        await RequireReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        var declaration = request.Id is { } id
            ? await store.RequireEditableAsync(id, cancellationToken).ConfigureAwait(false)
            : new CustomsDeclaration { DeclarationType = request.DeclarationType.Value! };
        Apply(declaration, request);
        declaration.Status = CustomsDeclarationStatuses.Draft;

        if (request.TraderDeclarationNumber.Value is { } number)
        {
            await RequireFreeNumberAsync(declaration.Id, number, cancellationToken).ConfigureAwait(false);
            declaration.TraderDeclarationNumber = number;
        }

        var replacements = request.Items.Value?.Select(Line).ToList();
        IReadOnlyList<CustomsDeclarationItem> lines;
        if (request.Id is null)
        {
            if (declaration.TraderDeclarationNumber.Length == 0)
            {
                declaration.TraderDeclarationNumber = await numbering.NextAsync(cancellationToken).ConfigureAwait(false);
            }

            await declarations.AddAsync(declaration, cancellationToken).ConfigureAwait(false);
            lines = await store.ReplaceItemsAsync(declaration.Id, replacements ?? [], cancellationToken).ConfigureAwait(false);
        }
        else
        {
            lines = replacements is null
                ? await store.ItemsAsync(declaration.Id, cancellationToken).ConfigureAwait(false)
                : await store.ReplaceItemsAsync(declaration.Id, replacements, cancellationToken).ConfigureAwait(false);
        }

        CustomsDeclarationStore.ApplyTotals(declaration, lines);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration, lines);
    }

    private async Task RequireFreeNumberAsync(Guid declarationId, string traderNumber, CancellationToken cancellationToken)
    {
        if (await declarations.AnyAsync(d => d.Id != declarationId && d.TraderDeclarationNumber == traderNumber, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("trader_declaration_number", "The trader declaration number has already been taken.");
        }
    }

    private async Task RequireReferencesAsync(SaveCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        if (request.DossierId.Value is { } dossier && !await dossiers.AnyAsync(d => d.Id == dossier, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("dossier_id");
        }

        if (request.DeliveryNoteId.Value is { } note && !await notes.AnyAsync(n => n.Id == note, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("delivery_note_id");
        }

        await RequireContactAsync("consignor_contact_id", request.ConsignorContactId, cancellationToken).ConfigureAwait(false);
        await RequireContactAsync("consignee_contact_id", request.ConsigneeContactId, cancellationToken).ConfigureAwait(false);
        await RequireContactAsync("importer_contact_id", request.ImporterContactId, cancellationToken).ConfigureAwait(false);
        var named = request.Items.Value?.Select(i => i.ProductId).OfType<Guid>().Distinct().ToList() ?? [];
        if (named.Count > 0 && await products.CountAsync(p => named.Contains(p.Id), cancellationToken).ConfigureAwait(false) != named.Count)
        {
            throw CustomsErrors.InvalidReference("product_id");
        }
    }

    private async Task RequireContactAsync(string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        if (value.Value is { } id && !await contacts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference(field);
        }
    }
}
