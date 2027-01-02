// <copyright file="GetSurveyTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reads one rule.
/// </summary>
/// <param name="templates">The rules.</param>
public sealed class GetSurveyTemplateQueryHandler(IRepository<SurveyTemplate> templates)
    : IRequestHandler<GetSurveyTemplateQuery, SurveyTemplateDto>
{
    /// <inheritdoc/>
    public Task<SurveyTemplateDto> Handle(GetSurveyTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SurveyTemplateDto> HandleCoreAsync(GetSurveyTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.TemplateNotFound();
        return SurveyViews.Template(template);
    }
}
