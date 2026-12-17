// <copyright file="CmmsWorkOrderMembers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Checks that an assigned person is a member of the company.</summary>
internal static class CmmsWorkOrderMembers
{
    /// <summary>Adds a failure when the user is not a member of the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="userId">The user, if sent.</param>
    /// <param name="memberships">The memberships.</param>
    /// <param name="tenants">The tenant of the request.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public static async Task CheckAsync(
        ICollection<ValidationFailure> failures,
        string field,
        Guid? userId,
        IRepository<TenantMembership> memberships,
        ITenantProvider tenants,
        CancellationToken cancellationToken)
    {
        if (userId is { } user
            && !(tenants.TenantId is { } tenantId && await memberships.AnyAsync(x => x.TenantId == tenantId && x.UserId == user, cancellationToken).ConfigureAwait(false)))
        {
            ContractRules.Add(failures, field, "The selected user is invalid.");
        }
    }
}
