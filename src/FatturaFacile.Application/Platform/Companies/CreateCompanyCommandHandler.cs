// <copyright file="CreateCompanyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// Handles <see cref="CreateCompanyCommand"/>: the code must be unique in the tenant (409) and the parent company must
/// exist (422). The tenant is stamped by the persistence layer.
/// </summary>
/// <param name="companies">The companies.</param>
/// <param name="unitOfWork">The unit of work, flushed so the response carries the audit stamps.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="access">The company access rules, required by the commands reserved to administrators.</param>
public sealed class CreateCompanyCommandHandler(IRepository<Company> companies, IUnitOfWork unitOfWork, IMapper mapper, CorporateAccess? access = null)
    : IRequestHandler<CreateCompanyCommand, CompanyDto>
{
    /// <inheritdoc/>
    public Task<CompanyDto> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CompanyDto> HandleCoreAsync(CreateCompanyCommand command, CancellationToken cancellationToken)
    {
        if (command.AdministratorsOnly)
        {
            // Fails closed: a reserved creation is never run without the access rules.
            var rules = access ?? throw new InvalidOperationException("The company access rules are not registered.");
            _ = await rules.RequireAdministratorAsync(cancellationToken).ConfigureAwait(false);
        }

        var company = new Company(command.Code, command.LegalName, command.Country, command.Currency);
        if (await companies.AnyAsync(c => c.Code == company.Code, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException(
                "company_code_taken",
                "A company with this code already exists.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = company.Code });
        }

        if (command.ParentCompanyId is { } parentId
            && !await companies.AnyAsync(c => c.Id == parentId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("parent_company_id", "The selected parent company id is invalid.");
        }

        company.UpdateRegistry(command.LegalName, command.TradeName, command.VatNumber, command.TaxCode);
        company.SetParent(command.ParentCompanyId);
        company.SetGroupStructure(
            command.ConsolidationMethod ?? CompanyConsolidationMethods.Full,
            command.OwnershipPercentage ?? 100m,
            command.SharesMasterData ?? false);
        await companies.AddAsync(company, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CompanyDto>(company);
    }
}
