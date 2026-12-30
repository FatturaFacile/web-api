// <copyright file="CreateCompanySiteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="CreateCompanySiteCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="sites">The sites.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCompanySiteCommandHandler(CorporateAccess access, IRepository<CompanySite> sites, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateCompanySiteCommand, CompanySiteDto>
{
    /// <inheritdoc/>
    public Task<CompanySiteDto> Handle(CreateCompanySiteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CompanySiteDto> HandleCoreAsync(CreateCompanySiteCommand request, CancellationToken cancellationToken)
    {
        var company = await access.RequireCompanyAsync(request.CompanyId, CompanyPermissions.CompaniesManage, cancellationToken).ConfigureAwait(false);
        var code = request.Code.Trim();
        if (await sites.AnyAsync(s => s.CompanyId == company.Id && s.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("code", "The code has already been taken.");
        }

        var site = new CompanySite
        {
            CompanyId = company.Id,
            Code = code,
            Name = request.Name.Trim(),
            SiteType = request.SiteType ?? CompanySiteTypes.Branch,
            AddressLine = request.AddressLine,
            City = request.City,
            PostalCode = request.PostalCode,
            Province = request.Province,
            Country = request.Country?.ToUpperInvariant() ?? "IT",
            CostCenterId = request.CostCenterId,
            ProfitCenterId = request.ProfitCenterId,
        };
        await sites.AddAsync(site, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CompanySiteDto>(site);
    }
}
