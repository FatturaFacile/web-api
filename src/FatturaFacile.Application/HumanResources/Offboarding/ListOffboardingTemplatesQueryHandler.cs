// <copyright file="ListOffboardingTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="ListOffboardingTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListOffboardingTemplatesQueryHandler(IRepository<OnboardingTemplate> templates, IGridQuery gridQuery)
    : IRequestHandler<ListOffboardingTemplatesQuery, GridResult<OnboardingTemplateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<OnboardingTemplateDto>> Handle(ListOffboardingTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OnboardingTemplateDto>> HandleCoreAsync(ListOffboardingTemplatesQuery request, CancellationToken cancellationToken)
    {
        var query = templates.Query().Where(x => x.Kind == OnboardingKinds.Offboarding).OrderBy(x => x.Name).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, OffboardingListing.Templates, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(OffboardingTemplateViews.TemplateOf);
    }
}
