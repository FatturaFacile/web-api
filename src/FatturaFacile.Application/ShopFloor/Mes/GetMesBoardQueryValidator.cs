// <copyright file="GetMesBoardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="GetMesBoardQuery"/>.</summary>
public sealed class GetMesBoardQueryValidator : AbstractValidator<GetMesBoardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMesBoardQueryValidator"/> class.</summary>
    /// <param name="centers">The work centers.</param>
    /// <param name="members">The tenant members.</param>
    public GetMesBoardQueryValidator(IRepository<ManufacturingWorkCenter> centers, TenantMemberLookup members)
    {
        this.CheckLookups<GetMesBoardQuery>(async (query, failures, cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(query.WorkCenterId))
            {
                ContractRules.Add(failures, "work_center_id", "The work center id field is required.");
            }
            else if (!Guid.TryParse(query.WorkCenterId, out var centerId) || !await centers.AnyAsync(c => c.Id == centerId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "work_center_id");
            }

            if (!string.IsNullOrWhiteSpace(query.OperatorId)
                && (!Guid.TryParse(query.OperatorId, out var operatorId) || !await members.ExistsAsync(operatorId, cancellationToken).ConfigureAwait(false)))
            {
                MasterDataRules.Invalid(failures, "operator_id");
            }
        });
    }
}
