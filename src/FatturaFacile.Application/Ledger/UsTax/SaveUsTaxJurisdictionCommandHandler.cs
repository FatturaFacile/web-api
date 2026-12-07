// <copyright file="SaveUsTaxJurisdictionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="SaveUsTaxJurisdictionCommand"/>: needs accounting access (Laravel policy "manageSettings"); the field the
/// level needs (county, city or ZIP prefix) must stay filled when a jurisdiction is updated.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="jurisdictions">The jurisdiction repository.</param>
/// <param name="rates">The rate repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveUsTaxJurisdictionCommandHandler(LedgerAccountingAccess access, IRepository<UsTaxJurisdiction> jurisdictions, IRepository<UsTaxRate> rates, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveUsTaxJurisdictionCommand, UsTaxJurisdictionDto>
{
    /// <inheritdoc/>
    public Task<UsTaxJurisdictionDto> Handle(SaveUsTaxJurisdictionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UsTaxJurisdictionDto> HandleCoreAsync(SaveUsTaxJurisdictionCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        if (command.Id is not { } id)
        {
            var created = new UsTaxJurisdiction(command.Code.Value!, command.Name.Value!, command.State.Value!, command.Level.Value!, command.County.Value, command.City.Value, command.ZipPrefix.Value);
            await jurisdictions.AddAsync(created, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return UsTaxJurisdictionDto.From(created, []);
        }

        var jurisdiction = await jurisdictions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw UsTaxErrors.JurisdictionMissing();
        var county = command.County.Or(jurisdiction.County);
        var city = command.City.Or(jurisdiction.City);
        var zip = command.ZipPrefix.Or(jurisdiction.ZipPrefix);
        var field = UsTaxVocabulary.RequiredLocator(jurisdiction.Level);
        if (field is not null && string.IsNullOrWhiteSpace(field switch { "county" => county, "city" => city, _ => zip }))
        {
            throw UsTaxErrors.Refuse(field, $"The {field.Replace('_', ' ')} field is required when level is {jurisdiction.Level}.");
        }

        jurisdiction.Revise(command.Code.Or(jurisdiction.Code) ?? jurisdiction.Code, command.Name.Or(jurisdiction.Name) ?? jurisdiction.Name, county, city, zip, command.IsActive.Or(jurisdiction.IsActive) ?? jurisdiction.IsActive);
        jurisdictions.Update(jurisdiction);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var own = await rates.ListAsync(r => r.JurisdictionId == jurisdiction.Id, cancellationToken).ConfigureAwait(false);
        return UsTaxJurisdictionDto.From(jurisdiction, own);
    }
}
