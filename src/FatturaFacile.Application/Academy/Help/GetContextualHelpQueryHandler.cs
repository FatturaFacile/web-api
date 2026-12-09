// <copyright file="GetContextualHelpQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Academy.Help;

/// <summary>
/// Handles <see cref="GetContextualHelpQuery"/>: the first locale of the fallback chain with a matching article wins;
/// within it an article of the tenant beats a shared one and the most specific pattern wins.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="articles">The articles.</param>
public sealed class GetContextualHelpQueryHandler(AcademyLearner learner, IRepository<ContextualHelpArticle> articles)
    : IRequestHandler<GetContextualHelpQuery, ContextualHelpDto>
{
    private const int TenantBonus = 1000;

    /// <inheritdoc/>
    public Task<ContextualHelpDto> Handle(GetContextualHelpQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContextualHelpDto> HandleCoreAsync(GetContextualHelpQuery query, CancellationToken cancellationToken)
    {
        var path = HelpRouteMatcher.Normalise(query.Route!.Trim());
        foreach (var locale in AcademyLocales.FallbackChain(learner.Locale(query.Locale)))
        {
            var candidates = await articles.ListAsync(a => a.Locale == locale, cancellationToken).ConfigureAwait(false);
            var best = candidates
                .Select(article => (Article: article, Score: HelpRouteMatcher.Score(article.RoutePattern, path)))
                .Where(c => c.Score != HelpRouteMatcher.NoMatch)
                .OrderByDescending(c => c.Article.TenantId is null ? c.Score : c.Score + TenantBonus)
                .ThenBy(c => c.Article.Id)
                .Select(c => c.Article)
                .FirstOrDefault();
            if (best is not null)
            {
                return new ContextualHelpDto(best.Id, best.RoutePattern, locale, best.Title, best.BodyMarkdown, best.FieldTooltipsJson);
            }
        }

        throw AcademyErrors.Help();
    }
}
