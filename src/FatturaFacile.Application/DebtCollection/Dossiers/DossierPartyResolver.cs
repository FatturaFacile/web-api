// <copyright file="DossierPartyResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Finds who the parties of an enforcement request are: the company, the debtor with its default address, and the competent office.</summary>
/// <param name="addresses">The addresses of the customers.</param>
/// <param name="creditor">The creditor reader.</param>
/// <param name="offices">The office finder.</param>
public sealed class DossierPartyResolver(IRepository<ContactAddress> addresses, DunningCreditor creditor, EnforcementOfficeFinder offices)
{
    /// <summary>Resolves the parties.</summary>
    /// <param name="customer">The debtor.</param>
    /// <param name="officeId">The office chosen by the user, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parties.</returns>
    public Task<DossierPartiesResult> ResolveAsync(Contact customer, Guid? officeId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);
        return ResolveCoreAsync(customer, officeId, cancellationToken);
    }

    private static DossierParty Debtor(Contact customer, ContactAddress? address) => new(
        CustomerNames.Of(customer),
        customer.UidNumber,
        ((address?.Street ?? string.Empty) + " " + (address?.HouseNumber ?? string.Empty)).Trim(),
        address?.PostalCode ?? string.Empty,
        address?.City ?? string.Empty,
        address?.StateCanton,
        customer.Country);

    private async Task<DossierPartiesResult> ResolveCoreAsync(Contact customer, Guid? officeId, CancellationToken cancellationToken)
    {
        var address = (await addresses.ListAsync(a => a.ContactId == customer.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(a => a.IsDefault).FirstOrDefault();
        var office = await offices.FindAsync(officeId, address?.PostalCode, cancellationToken).ConfigureAwait(false);
        return new DossierPartiesResult(await creditor.ReadAsync(cancellationToken).ConfigureAwait(false), Debtor(customer, address), office);
    }
}
