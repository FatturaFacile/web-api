// <copyright file="F24IssueTranslator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Translates the problems of a delegation.</summary>
/// <param name="translator">The translator.</param>
public sealed class F24IssueTranslator(ITranslator translator)
{
    /// <summary>Translates the problems, keeping the code when there is no translation.</summary>
    /// <param name="issues">The problems.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The translated problems.</returns>
    public Task<IReadOnlyList<F24IssueDto>> TranslateAsync(IReadOnlyList<F24Issue> issues, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(issues);
        return TranslateCoreAsync(issues, cancellationToken);
    }

    private async Task<IReadOnlyList<F24IssueDto>> TranslateCoreAsync(IReadOnlyList<F24Issue> issues, CancellationToken cancellationToken)
    {
        var result = new List<F24IssueDto>(issues.Count);
        foreach (var issue in issues)
        {
            var message = await translator.TranslateAsync("treasury.f24_issues." + issue.Code, locale: null, issue.Params, cancellationToken).ConfigureAwait(false);
            result.Add(new F24IssueDto(issue.Path, issue.Code, issue.Params, message ?? issue.Code));
        }

        return result;
    }
}
