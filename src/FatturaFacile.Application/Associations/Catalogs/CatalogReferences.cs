// <copyright file="CatalogReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Checks that the identifiers of a payload point at records the company can see.</summary>
/// <param name="services">The services of the request.</param>
public sealed class CatalogReferences(IServiceProvider services)
{
    /// <summary>Tells whether the record exists.</summary>
    /// <param name="reference">The kind of record.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when visible to the company.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The kind of record is unknown.</exception>
    public Task<bool> ExistsAsync(CatalogReference reference, Guid id, CancellationToken cancellationToken) => reference switch
    {
        CatalogReference.RegistryType => AnyAsync<AssociationRegistryType>(id, cancellationToken),
        CatalogReference.FeePlan => AnyAsync<AssociationFeePlan>(id, cancellationToken),
        CatalogReference.LedgerAccount => AnyAsync<LedgerAccount>(id, cancellationToken),
        CatalogReference.CostCenter => AnyAsync<CostCenter>(id, cancellationToken),
        CatalogReference.Contact => AnyAsync<Contact>(id, cancellationToken),
        CatalogReference.Invoice => AnyAsync<Invoice>(id, cancellationToken),
        CatalogReference.Member => AnyAsync<AssociationMember>(id, cancellationToken),
        CatalogReference.Department => AnyAsync<AssociationDepartment>(id, cancellationToken),
        CatalogReference.Volunteer => AnyAsync<AssociationVolunteer>(id, cancellationToken),
        CatalogReference.Sponsor => AnyAsync<AssociationSponsor>(id, cancellationToken),
        CatalogReference.Campaign => AnyAsync<AssociationCampaign>(id, cancellationToken),
        CatalogReference.Discipline => AnyAsync<AssociationDiscipline>(id, cancellationToken),
        CatalogReference.SportCollaborator => AnyAsync<AssociationSportCollaborator>(id, cancellationToken),
        _ => throw new ArgumentOutOfRangeException(nameof(reference)),
    };

    private Task<bool> AnyAsync<T>(Guid id, CancellationToken cancellationToken)
        where T : class, Domain.Primitives.IEntity =>
        ((IRepository<T>)services.GetService(typeof(IRepository<T>))!).AnyAsync(e => e.Id == id, cancellationToken);
}
