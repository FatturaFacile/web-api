// <copyright file="CreateCmmsWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="CreateCmmsWorkOrderCommand"/>.</summary>
public sealed class CreateCmmsWorkOrderCommandValidator : AbstractValidator<CreateCmmsWorkOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCmmsWorkOrderCommandValidator"/> class.</summary>
    /// <param name="memberships">The memberships of the company.</param>
    /// <param name="tenants">The tenant of the request.</param>
    public CreateCmmsWorkOrderCommandValidator(IRepository<TenantMembership> memberships, ITenantProvider tenants)
    {
        this.Check((command, failures) =>
        {
            CmmsWorkOrderRules.Check(failures, command, Presence.Required);
            ContractRules.OneOf(failures, "type", command.Type, Presence.Optional, CmmsWorkOrderVocabulary.Types);
            ContractRules.OneOf(failures, "status", command.Status, Presence.Optional, [CmmsWorkOrderVocabulary.Draft, CmmsWorkOrderVocabulary.Open]);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await CmmsWorkOrderMembers.CheckAsync(failures, "assigned_to_user_id", command.AssignedToUserId.Value, memberships, tenants, cancellationToken).ConfigureAwait(false);
            await CmmsWorkOrderMembers.CheckAsync(failures, "technician_id", command.TechnicianId.Value, memberships, tenants, cancellationToken).ConfigureAwait(false);
        });
    }
}
