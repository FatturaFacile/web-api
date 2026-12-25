// <copyright file="SaveResponsibilityCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="SaveResponsibilityCenterCommand"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="companies">The companies.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveResponsibilityCenterCommandHandler(
    IRepository<ResponsibilityCenter> centers,
    IRepository<Company> companies,
    IRepository<ControllingCostCenter> costCenters,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveResponsibilityCenterCommand, ResponsibilityCenterDto>
{
    /// <inheritdoc/>
    public Task<ResponsibilityCenterDto> Handle(SaveResponsibilityCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SaveResponsibilityCenterCommand request, ResponsibilityCenter center)
    {
        center.ParentId = request.ParentId.Or(center.ParentId);
        center.CompanyId = request.CompanyId.Or(center.CompanyId);
        center.AnalyticalCostCenterId = request.AnalyticalCostCenterId.Or(center.AnalyticalCostCenterId);
        center.Code = request.Code.Value?.Trim() ?? center.Code;
        center.Name = request.Name.Value?.Trim() ?? center.Name;
        center.Description = request.Description.Or(center.Description);
        center.CenterType = request.CenterType.Value ?? center.CenterType;
        center.ManagerUserId = request.ManagerUserId.Or(center.ManagerUserId);
        center.ManagerName = request.ManagerName.Or(center.ManagerName);
        center.Currency = request.Currency.Value ?? center.Currency;
        center.InvestedCapital = request.InvestedCapital.Value ?? center.InvestedCapital;
        center.InternalTransferPricingRule = request.InternalTransferPricingRule.Value ?? center.InternalTransferPricingRule;
        center.InternalMarkupPct = request.InternalMarkupPct.Value ?? center.InternalMarkupPct;
        center.IsActive = request.IsActive.Value ?? center.IsActive;
        center.ValidFrom = request.ValidFrom.Or(center.ValidFrom);
        center.ValidTo = request.ValidTo.Or(center.ValidTo);
    }

    private static RequestValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });

    private async Task<ResponsibilityCenterDto> HandleCoreAsync(SaveResponsibilityCenterCommand request, CancellationToken cancellationToken)
    {
        ResponsibilityCenter? existing = null;
        if (request.Id is { } id)
        {
            existing = await centers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ResponsibilityCenterErrors.CenterNotFound();
        }

        var center = existing ?? new ResponsibilityCenter();
        var (previousCompany, previousCostCenter, previousParent) = (center.CompanyId, center.AnalyticalCostCenterId, center.ParentId);
        Apply(request, center);
        if (center.ValidTo < center.ValidFrom)
        {
            throw Invalid("valid_to", "The valid to field must be a date after or equal to valid from.");
        }

        await EnsureCodeAsync(center, cancellationToken).ConfigureAwait(false);
        if (center.ParentId is { } parent && center.ParentId != previousParent)
        {
            await EnsureParentAsync(center.Id, parent, cancellationToken).ConfigureAwait(false);
        }

        if (center.CompanyId is { } company && center.CompanyId != previousCompany
            && !await companies.AnyAsync(c => c.Id == company, cancellationToken).ConfigureAwait(false))
        {
            throw Invalid("company_id", "The selected company id is invalid.");
        }

        if (center.AnalyticalCostCenterId is { } costCenter && center.AnalyticalCostCenterId != previousCostCenter)
        {
            await EnsureCostCenterAsync(center.Id, costCenter, cancellationToken).ConfigureAwait(false);
        }

        if (existing is null)
        {
            await centers.AddAsync(center, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            centers.Update(center);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ResponsibilityCenterDto>(center);
    }

    private async Task EnsureCodeAsync(ResponsibilityCenter center, CancellationToken cancellationToken)
    {
        var (id, code) = (center.Id, center.Code);
        if (await centers.AnyAsync(c => c.Id != id && c.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw Invalid("code", "The code has already been taken.");
        }
    }

    private async Task EnsureParentAsync(Guid id, Guid parent, CancellationToken cancellationToken)
    {
        var all = await centers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (parent == id || !all.Any(c => c.Id == parent))
        {
            throw ResponsibilityCenterErrors.InvalidParent();
        }

        if (CenterHierarchy.DescendantIds(CenterTree.Nodes(all), id).Contains(parent))
        {
            throw ResponsibilityCenterErrors.Cycle();
        }
    }

    /// <summary>A cost center feeds one responsibility center only, otherwise its postings would be counted twice.</summary>
    /// <param name="id">The center.</param>
    /// <param name="costCenter">The cost center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="RequestValidationException">When the cost center does not exist or is already linked.</exception>
    private async Task EnsureCostCenterAsync(Guid id, Guid costCenter, CancellationToken cancellationToken)
    {
        if (!await costCenters.AnyAsync(c => c.Id == costCenter, cancellationToken).ConfigureAwait(false))
        {
            throw Invalid("analytical_cost_center_id", "The selected analytical cost center id is invalid.");
        }

        if (await centers.AnyAsync(c => c.Id != id && c.AnalyticalCostCenterId == costCenter, cancellationToken).ConfigureAwait(false))
        {
            throw Invalid("analytical_cost_center_id", "The analytical cost center is already linked to another responsibility center.");
        }
    }
}
