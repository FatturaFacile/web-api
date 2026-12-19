// <copyright file="CreateCandidateApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="CreateCandidateApplicationCommand"/>: the CV is stored privately, the personal data are stored protected and the candidate lands in
/// the applied column. Parsing the CV is not ported, so a CV stays "pending".
/// </summary>
/// <param name="openings">The job openings.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="intake">The reference and duplicate rules of new applications.</param>
/// <param name="stages">Keeps the stage history.</param>
/// <param name="reader">Reads the recruiting settings.</param>
/// <param name="loader">Shows the application.</param>
/// <param name="files">Stores the CV.</param>
/// <param name="protector">Protects the personal data.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCandidateApplicationCommandHandler(
    IRepository<JobOpening> openings,
    IRepository<CandidateApplication> applications,
    CandidateIntake intake,
    CandidateStages stages,
    RecruitingConfigurationReader reader,
    CandidateLoader loader,
    IHrDocumentFileStore files,
    ISecretProtector protector,
    ITenantProvider tenants,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateCandidateApplicationCommand, CandidateApplicationDto>
{
    /// <summary>The version recorded for a consent that HR entered by hand.</summary>
    public const string ManualConsentVersion = "manual";

    /// <inheritdoc/>
    public Task<CandidateApplicationDto> Handle(CreateCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private string? Protect(string? value) => string.IsNullOrEmpty(value) ? null : protector.Protect(value);

    private async Task<CandidateApplicationDto> HandleCoreAsync(CreateCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        var opening = await openings.GetByIdAsync(request.JobOpeningId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        if (JobOpeningStatuses.Closed.Contains(opening.Status, StringComparer.Ordinal))
        {
            throw RecruitingOpeningErrors.OpeningNotOpen();
        }

        var email = request.Email.Value!.Trim().ToLowerInvariant();
        await intake.EnsureNotDuplicateAsync(opening.Id, email, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        var months = request.RetentionMonths.Or(fallback: null) ?? (await reader.RowAsync(cancellationToken).ConfigureAwait(false))?.RetentionDefaultMonths ?? RecruitingCareersSettings.DefaultRetentionMonths;
        var application = new CandidateApplication
        {
            Reference = await intake.NextReferenceAsync(now, cancellationToken).ConfigureAwait(false),
            JobOpeningId = opening.Id,
            FirstName = protector.Protect(request.FirstName.Value!.Trim()),
            LastName = protector.Protect(request.LastName.Value!.Trim()),
            Email = protector.Protect(email),
            Phone = Protect(request.Phone.Or(fallback: null)),
            CoverLetter = Protect(request.CoverLetter.Or(fallback: null)),
            Locale = request.Locale.Or(fallback: null) ?? RecruitingTexts.LocaleOf(CultureInfo.CurrentUICulture.Name),
            Source = request.Source.Or(fallback: null) ?? ApplicationSources.Manual,
            Stage = ApplicationStages.Applied,
            StageEnteredAt = now,
            BoardPosition = await stages.NextPositionAsync(opening.Id, ApplicationStages.Applied, cancellationToken).ConfigureAwait(false),
            CvParseStatus = request.Cv is null ? CvParseStatuses.NotProvided : CvParseStatuses.Pending,
            ConsentGivenAt = now,
            ConsentTextVersion = ManualConsentVersion,
            PrivacyConsentExpiresAt = now.AddMonths(months),
            RetentionMonths = months,
        };
        if (request.Cv is { } cv)
        {
            application.CvStorageKey = $"recruiting/{tenants.TenantId:N}/{Guid.CreateVersion7():N}.{DocumentFileRules.ExtensionOf(cv.FileName)}";
            application.CvOriginalName = DocumentFileRules.NameOf(cv.FileName);
            application.CvMimeType = CandidateCvRules.ContentTypeOf(cv);
            application.CvSizeBytes = cv.Content.Length;
            await files.SaveAsync(application.CvStorageKey, cv.Content, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            await applications.AddAsync(application, cancellationToken).ConfigureAwait(false);
            await stages.OpenAsync(application, note: null, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            if (application.CvStorageKey is not null)
            {
                await files.DeleteAsync(application.CvStorageKey).ConfigureAwait(false);
            }

            throw;
        }

        return await loader.DetailAsync(application, cancellationToken).ConfigureAwait(false);
    }
}
