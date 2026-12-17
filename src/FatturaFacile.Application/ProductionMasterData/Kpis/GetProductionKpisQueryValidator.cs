// <copyright file="GetProductionKpisQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Kpis;

/// <summary>Validates the KPI window.</summary>
public sealed class GetProductionKpisQueryValidator : AbstractValidator<GetProductionKpisQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetProductionKpisQueryValidator"/> class.</summary>
    /// <param name="centers">The work centers.</param>
    public GetProductionKpisQueryValidator(IRepository<ManufacturingWorkCenter> centers)
    {
        this.Check((query, failures) => MasterDataRules.Window(failures, query.From, query.To));
        this.CheckLookups(async (query, failures, cancellationToken) =>
        {
            if (!string.IsNullOrEmpty(query.WorkCenterId)
                && !(Guid.TryParse(query.WorkCenterId, out var id) && await centers.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false)))
            {
                MasterDataRules.Invalid(failures, "work_center_id");
            }
        });
    }
}
