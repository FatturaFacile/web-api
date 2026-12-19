// <copyright file="ApplyToJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="ApplyToJobCommand"/>: the CV is stored privately, the personal data are stored protected, the privacy consent is
/// recorded and the candidate lands in the applied column. Parsing the CV and the candidate e-mails are not ported.
/// </summary>
/// <param name="resolver">Finds the company of the slug.</param>
/// <param name="feed">Reads the published openings.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="files">Stores the CV.</param>
/// <param name="protector">Protects the personal data.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApplyToJobCommandHandler(
    CareersTenantResolver resolver,
    JobFeedBuilder feed,
    IRepository<CandidateApplication> applications,
    IHrDocumentFileStore files,
    ISecretProtector protector,
    ITenantProvider tenants,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ApplyToJobCommand, ApplicationReceivedDto>
{
    private const string ReferenceAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <inheritdoc/>
    public Task<ApplicationReceivedDto> Handle(ApplyToJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ApplicationReceivedDto> HandleCoreAsync(ApplyToJobCommand request, CancellationToken cancellationToken)
    {
        var careers = await resolver.ResolveAsync(request.Slug, cancellationToken).ConfigureAwait(false);
        var opening = await feed.PublicOneAsync(request.JobId, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        if (!string.Equals(request.ConsentTextVersion.Value, careers.Settings.ConsentTextVersion, StringComparison.Ordinal))
        {
            throw new ValidationException([new ValidationFailure("consent_text_version", "The selected consent text version is invalid.")]);
        }

        var email = request.Email.Value!.Trim().ToLowerInvariant();
        await EnsureNotDuplicateAsync(opening.Id, email, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        var cv = request.Cv!;
        var application = new CandidateApplication
        {
            Reference = await NextReferenceAsync(now, cancellationToken).ConfigureAwait(false),
            JobOpeningId = opening.Id,
            FirstName = protector.Protect(request.FirstName.Value!.Trim()),
            LastName = protector.Protect(request.LastName.Value!.Trim()),
            Email = protector.Protect(email),
            Phone = request.Phone.Or(fallback: null) is { Length: > 0 } phone ? protector.Protect(phone) : null,
            CoverLetter = request.CoverLetter.Or(fallback: null) is { Length: > 0 } letter ? protector.Protect(letter) : null,
            Locale = request.Locale.Value!,
            Source = ApplicationSources.CareersPage,
            Stage = ApplicationStages.Applied,
            StageEnteredAt = now,
            BoardPosition = await NextBoardPositionAsync(opening.Id, cancellationToken).ConfigureAwait(false),
            CvStorageKey = $"recruiting/{tenants.TenantId:N}/{Guid.CreateVersion7():N}.{DocumentFileRules.ExtensionOf(cv.FileName)}",
            CvOriginalName = DocumentFileRules.NameOf(cv.FileName),
            CvMimeType = CandidateCvRules.ContentTypeOf(cv),
            CvSizeBytes = cv.Content.Length,
            CvParseStatus = CvParseStatuses.Pending,
            ConsentGivenAt = now,
            ConsentTextVersion = request.ConsentTextVersion.Value,
            PrivacyConsentExpiresAt = now.AddMonths(careers.Settings.RetentionDefaultMonths),
            RetentionMonths = careers.Settings.RetentionDefaultMonths,
        };
        await files.SaveAsync(application.CvStorageKey, cv.Content, cancellationToken).ConfigureAwait(false);
        try
        {
            await applications.AddAsync(application, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await files.DeleteAsync(application.CvStorageKey).ConfigureAwait(false);
            throw;
        }

        return new ApplicationReceivedDto { Reference = application.Reference, Message = RecruitingTexts.ApplicationReceived(application.Locale) };
    }

    private async Task EnsureNotDuplicateAsync(Guid openingId, string email, CancellationToken cancellationToken)
    {
        var open = await applications.ListAsync(x => x.JobOpeningId == openingId && x.Stage != ApplicationStages.Rejected, cancellationToken).ConfigureAwait(false);
        if (open.Any(x => x.AnonymizedAt == null && x.Email != null && string.Equals(protector.Unprotect(x.Email), email, StringComparison.OrdinalIgnoreCase)))
        {
            throw RecruitingOpeningErrors.DuplicateApplication();
        }
    }

    private async Task<int> NextBoardPositionAsync(Guid openingId, CancellationToken cancellationToken)
    {
        var column = await applications.ListAsync(x => x.JobOpeningId == openingId && x.Stage == ApplicationStages.Applied, cancellationToken).ConfigureAwait(false);
        return column.Count == 0 ? 0 : column.Max(x => x.BoardPosition) + 1;
    }

    private async Task<string> NextReferenceAsync(DateTime now, CancellationToken cancellationToken)
    {
        while (true)
        {
            var reference = $"APP-{now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{RandomNumberGenerator.GetString(ReferenceAlphabet, 6)}";
            if (!await applications.AnyAsync(x => x.Reference == reference, cancellationToken).ConfigureAwait(false))
            {
                return reference;
            }
        }
    }
}
