// <copyright file="GetJobOpeningBoardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetJobOpeningBoardQuery"/>: the personal data are stored protected, so the search runs on the decrypted cards.</summary>
/// <param name="openings">The openings.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="loader">Builds the opening view.</param>
/// <param name="reader">Reads the stage switches.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
public sealed class GetJobOpeningBoardQueryHandler(
    IRepository<JobOpening> openings,
    IRepository<CandidateApplication> applications,
    JobOpeningLoader loader,
    RecruitingConfigurationReader reader,
    ISecretProtector protector) : IRequestHandler<GetJobOpeningBoardQuery, JobOpeningBoardDto>
{
    /// <inheritdoc/>
    public Task<JobOpeningBoardDto> Handle(GetJobOpeningBoardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(CandidateCardDto card, string? search) =>
        string.IsNullOrWhiteSpace(search)
        || card.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase)
        || card.LastName.Contains(search, StringComparison.OrdinalIgnoreCase)
        || (card.Email?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);

    private async Task<JobOpeningBoardDto> HandleCoreAsync(GetJobOpeningBoardQuery request, CancellationToken cancellationToken)
    {
        var opening = await openings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        var locale = RecruitingTexts.LocaleOf(CultureInfo.CurrentUICulture.Name);
        var title = JobOpeningTexts.Localized(opening, locale).Texts.Title;
        var configuration = await reader.ViewAsync(await reader.RowAsync(cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var cards = (await applications.ListAsync(x => x.JobOpeningId == opening.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.BoardPosition)
            .ThenBy(x => x.CreatedAt)
            .Select(x => CandidateViews.CardOf(x, title, protector))
            .Where(x => Matches(x, request.Search))
            .ToList();
        var stages = configuration.Pipeline.Stages.Select(setting => new BoardStageDto
        {
            Stage = setting.Stage,
            Label = setting.Labels[locale],
            Enabled = setting.Enabled,
            Count = cards.Count(x => string.Equals(x.Stage, setting.Stage, StringComparison.Ordinal)),
            Applications = [.. cards.Where(x => string.Equals(x.Stage, setting.Stage, StringComparison.Ordinal))],
        });
        return new JobOpeningBoardDto
        {
            JobOpening = (await loader.ViewAsync([opening], cancellationToken).ConfigureAwait(false))[0],
            Stages = [.. stages],
        };
    }
}
