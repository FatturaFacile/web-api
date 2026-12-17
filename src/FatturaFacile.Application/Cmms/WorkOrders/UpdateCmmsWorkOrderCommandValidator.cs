// <copyright file="UpdateCmmsWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="UpdateCmmsWorkOrderCommand"/>.</summary>
public sealed class UpdateCmmsWorkOrderCommandValidator : AbstractValidator<UpdateCmmsWorkOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCmmsWorkOrderCommandValidator"/> class.</summary>
    /// <param name="memberships">The memberships of the company.</param>
    /// <param name="tenants">The tenant of the request.</param>
    public UpdateCmmsWorkOrderCommandValidator(IRepository<TenantMembership> memberships, ITenantProvider tenants)
    {
        this.Check((command, failures) =>
        {
            CmmsWorkOrderRules.Check(failures, command, Presence.Optional);
            CmmsWorkOrderRules.Prohibit(failures, "asset_id", command.AssetId.HasValue);
            CmmsWorkOrderRules.Prohibit(failures, "type", command.Type.HasValue);
            CmmsWorkOrderRules.Prohibit(failures, "status", command.Status.HasValue);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await CmmsWorkOrderMembers.CheckAsync(failures, "assigned_to_user_id", command.AssignedToUserId.Value, memberships, tenants, cancellationToken).ConfigureAwait(false);
            await CmmsWorkOrderMembers.CheckAsync(failures, "technician_id", command.TechnicianId.Value, memberships, tenants, cancellationToken).ConfigureAwait(false);
        });
    }
}
