// <copyright file="AssignCustodianCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Custody;

/// <summary>Validates <see cref="AssignCustodianCommand"/> (Laravel "AssignCustodianRequest").</summary>
public sealed class AssignCustodianCommandValidator : AbstractValidator<AssignCustodianCommand>
{
    private const int DepartmentLimit = 100;

    /// <summary>Initializes a new instance of the <see cref="AssignCustodianCommandValidator"/> class.</summary>
    /// <param name="memberships">The memberships of the company.</param>
    /// <param name="tenants">The active tenant.</param>
    public AssignCustodianCommandValidator(IRepository<TenantMembership> memberships, ITenantProvider tenants)
    {
        ArgumentNullException.ThrowIfNull(memberships);
        ArgumentNullException.ThrowIfNull(tenants);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "custodian_user_id", command.CustodianUserId, Presence.Required);
            ContractRules.Text(failures, "department", command.Department, Presence.Optional, DepartmentLimit);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.CustodianUserId.Value is { } user && !(tenants.TenantId is { } tenantId && await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == user, cancellationToken).ConfigureAwait(false)))
            {
                ContractRules.Add(failures, "custodian_user_id", "The selected custodian user id is invalid.");
            }
        });
    }
}
