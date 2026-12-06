// <copyright file="GetCompanyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// Handles <see cref="GetCompanyQuery"/>; a company of another tenant is not visible and answers 404.
/// </summary>
/// <param name="companies">The companies.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCompanyQueryHandler(IRepository<Company> companies, IMapper mapper) : IRequestHandler<GetCompanyQuery, CompanyDto>
{
    /// <inheritdoc/>
    public Task<CompanyDto> Handle(GetCompanyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CompanyDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = await companies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Company), id);
        return mapper.Map<CompanyDto>(company);
    }
}
