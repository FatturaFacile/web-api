// <copyright file="UpdateGroupCompanyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="UpdateGroupCompanyCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="companies">The companies.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateGroupCompanyCommandHandler(CorporateAccess access, IRepository<Company> companies, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateGroupCompanyCommand, CompanyDto>
{
    /// <inheritdoc/>
    public Task<CompanyDto> Handle(UpdateGroupCompanyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task EnsureParentAsync(Guid id, Guid? parentId, CancellationToken cancellationToken)
    {
        if (parentId is not { } parent)
        {
            return;
        }

        var parents = (await companies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.ParentCompanyId);
        if (parent == id || !parents.ContainsKey(parent))
        {
            throw RequestValidationException.ForField("parent_company_id", "The selected parent company id is invalid.");
        }

        var visited = new HashSet<Guid>();
        for (Guid? current = parent; current is { } step && visited.Add(step); current = parents.GetValueOrDefault(step))
        {
            if (step == id)
            {
                throw RequestValidationException.ForField("parent_company_id", "The parent company is one of the subsidiaries of this company.");
            }
        }
    }

    private async Task<CompanyDto> HandleCoreAsync(UpdateGroupCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await access.RequireCompanyAsync(request.Id, CompanyPermissions.CompaniesManage, cancellationToken).ConfigureAwait(false);
        if (request.ParentCompanyId.HasValue)
        {
            await EnsureParentAsync(company.Id, request.ParentCompanyId.Value, cancellationToken).ConfigureAwait(false);
            company.SetParent(request.ParentCompanyId.Value);
        }

        company.UpdateRegistry(
            request.LegalName.Or(company.LegalName) ?? company.LegalName,
            request.TradeName.Or(company.TradeName),
            request.VatNumber.Or(company.VatNumber),
            request.TaxCode.Or(company.TaxCode));
        company.SetGroupStructure(
            request.ConsolidationMethod.Value ?? company.ConsolidationMethod,
            request.OwnershipPercentage.Value ?? company.OwnershipPercentage,
            request.SharesMasterData.Value ?? company.SharesMasterData);
        if (request.IsActive.Value is { } active)
        {
            if (active)
            {
                company.Activate();
            }
            else
            {
                company.Deactivate();
            }
        }

        companies.Update(company);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CompanyDto>(company);
    }
}
