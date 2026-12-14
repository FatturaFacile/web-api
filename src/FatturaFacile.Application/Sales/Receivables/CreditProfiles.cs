// <copyright file="CreditProfiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Loads and saves the credit profile of a customer; a customer without a profile gets one the first time it is needed.
/// </summary>
/// <param name="profiles">The credit profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreditProfiles(IRepository<CustomerCreditProfile> profiles, IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Finds the profile of a customer.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile, or <see langword="null"/> when the customer has none.</returns>
    public async Task<CustomerCreditProfile?> FindAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var existing = (await profiles.ListAsync(p => p.CustomerId == customerId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return existing is null ? null : await profiles.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false) ?? existing;
    }

    /// <summary>
    /// Gets the profile of a customer (a tracked instance), creating and saving an empty one when there is none.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    public async Task<CustomerCreditProfile> GetOrCreateAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var existing = await FindAsync(customerId, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return existing;
        }

        var created = new CustomerCreditProfile(customerId);
        await profiles.AddAsync(created, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return created;
    }

    /// <summary>
    /// Gets the profile of a customer (a tracked instance), staging an empty one for insertion without saving when there is none.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    public async Task<CustomerCreditProfile> GetOrStageAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var existing = await FindAsync(customerId, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return existing;
        }

        var created = new CustomerCreditProfile(customerId);
        await profiles.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }

    /// <summary>
    /// Saves the changes made to a profile.
    /// </summary>
    /// <param name="profile">The profile (a tracked instance).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the profile is saved.</returns>
    public Task SaveAsync(CustomerCreditProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        profiles.Update(profile);
        return unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
