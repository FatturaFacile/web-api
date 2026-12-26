// <copyright file="ListOaiConfigurationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListOaiConfigurationsQuery"/>.</summary>
/// <param name="configurations">The configurations.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOaiConfigurationsQueryHandler(IRepository<OaiCompanyConfiguration> configurations, OaiStore store, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOaiConfigurationsQuery, GridResult<OaiConfigurationDto>>
{
    private static readonly GridColumnMap<OaiCompanyConfiguration> Columns = new GridColumnMap<OaiCompanyConfiguration>()
        .Add("id", c => c.Id)
        .Add("country", c => c.Country)
        .Add("name", c => c.Name)
        .Add("fiscal_id", c => c.FiscalId)
        .Add("email", c => c.Email)
        .Add("active", c => c.Active)
        .Add("created_at", c => c.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OaiConfigurationDto>> Handle(ListOaiConfigurationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OaiConfigurationDto>> HandleCoreAsync(ListOaiConfigurationsQuery request, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var source = configurations.Query().Where(c => c.CompanyId == company);
        if (request.Country is { } country)
        {
            source = source.Where(c => c.Country == country);
        }

        var result = await grid.ExecuteAsync(source.OrderBy(c => c.Country).ThenBy(c => c.Name).ThenBy(c => c.Id), Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OaiConfigurationDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OaiConfigurationDto>([.. page.Items.Select(mapper.Map<OaiConfigurationDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
