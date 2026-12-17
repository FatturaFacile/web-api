// <copyright file="AssignCmmsWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="AssignCmmsWorkOrderCommand"/>.</summary>
public sealed class AssignCmmsWorkOrderCommandValidator : AbstractValidator<AssignCmmsWorkOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignCmmsWorkOrderCommandValidator"/> class.</summary>
    /// <param name="memberships">The memberships of the company.</param>
    /// <param name="tenants">The tenant of the request.</param>
    public AssignCmmsWorkOrderCommandValidator(IRepository<TenantMembership> memberships, ITenantProvider tenants)
    {
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await CmmsWorkOrderMembers.CheckAsync(failures, "assigned_to_user_id", command.AssignedToUserId.Value, memberships, tenants, cancellationToken).ConfigureAwait(false);
            await CmmsWorkOrderMembers.CheckAsync(failures, "technician_id", command.TechnicianId.Value, memberships, tenants, cancellationToken).ConfigureAwait(false);
        });
    }
}
