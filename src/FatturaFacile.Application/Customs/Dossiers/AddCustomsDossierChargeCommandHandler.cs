// <copyright file="AddCustomsDossierChargeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="AddCustomsDossierChargeCommand"/>.</summary>
/// <param name="store">The dossiers.</param>
/// <param name="charges">The charges.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddCustomsDossierChargeCommandHandler(CustomsDossierStore store, IRepository<CustomsDossierCharge> charges, IRepository<Contact> contacts, IUnitOfWork unitOfWork)
    : IRequestHandler<AddCustomsDossierChargeCommand, CustomsDossierChargeDto>
{
    /// <inheritdoc/>
    public Task<CustomsDossierChargeDto> Handle(AddCustomsDossierChargeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDossierChargeDto> HandleCoreAsync(AddCustomsDossierChargeCommand request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.SupplierContactId.Value is { } supplier && !await contacts.AnyAsync(c => c.Id == supplier, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("supplier_contact_id");
        }

        var charge = new CustomsDossierCharge
        {
            DossierId = dossier.Id,
            Kind = request.Kind.Value!,
            Category = request.Category.Value!,
            IsDirect = request.IsDirect.Value ?? true,
            Description = request.Description.Value!,
            Amount = CustomsDossierCalculator.Round(request.Amount.Value!.Value),
            Currency = dossier.Currency,
            TaxRate = request.TaxRate.Value,
            SupplierContactId = request.SupplierContactId.Value,
        };
        await charges.AddAsync(charge, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(charge);
    }
}
