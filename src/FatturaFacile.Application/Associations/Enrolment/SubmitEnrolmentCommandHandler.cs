// <copyright file="SubmitEnrolmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Handles <see cref="SubmitEnrolmentCommand"/>.</summary>
/// <param name="resolver">The form resolver.</param>
/// <param name="documents">The form documents.</param>
/// <param name="registrar">The registrar of candidates.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="membershipTypes">The membership types.</param>
/// <param name="years">The associative years.</param>
/// <param name="members">The members.</param>
/// <param name="applications">The applications.</param>
/// <param name="uploads">The uploads.</param>
/// <param name="activator">The activator.</param>
/// <param name="areaLinks">The area link sender.</param>
/// <param name="boardAgenda">The board agenda.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="translator">The translator.</param>
/// <param name="files">The file store.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="options">The options.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SubmitEnrolmentCommandHandler(
    EnrolmentFormResolver resolver,
    IRepository<AssociationEnrolmentFormDocument> documents,
    EnrolmentCandidateRegistrar registrar,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> membershipTypes,
    IRepository<AssociationYear> years,
    IRepository<AssociationMember> members,
    IRepository<AssociationEnrolmentApplication> applications,
    IRepository<AssociationEnrolmentUpload> uploads,
    AssociationMembershipActivator activator,
    AssociationAreaLinkSender areaLinks,
    AssociationBoardAgenda boardAgenda,
    IAssociationMailer mailer,
    ITranslator translator,
    IAssociationFileStore files,
    ISecretProtector protector,
    IOptions<AssociationOptions> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitEnrolmentCommand, SubmitEnrolmentResultDto>
{
    private const string TrackingAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    private static readonly string[] ClosedStatuses = ["rejected", "ceased"];

    /// <inheritdoc/>
    public Task<SubmitEnrolmentResultDto> Handle(SubmitEnrolmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubmitEnrolmentResultDto> HandleCoreAsync(SubmitEnrolmentCommand request, CancellationToken cancellationToken)
    {
        var (form, tenant) = await resolver.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        if (!EnrolmentFormRules.IsOpen(form, now))
        {
            throw AssociationErrors.Conflict("associations.form_closed", "This form does not accept applications.");
        }

        var formDocuments = await documents.ListAsync(d => d.FormId == form.Id, cancellationToken).ConfigureAwait(false);
        var failures = EnrolmentSubmissionCheck.Check(request, EnrolmentFormRules.Fields(form), formDocuments, options.Value.UploadMaxKilobytes);
        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        var trackingCode = RandomNumberGenerator.GetString(TrackingAlphabet, 40);
        AssociationMember member;
        var approved = false;
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var hash = AssociationBlindIndex.TaxCode(request.Person.TaxCode!, form.TenantId!.Value, options.Value.CredentialSecret);
            var found = await members.ListAsync(m => m.TaxCodeHash == hash, cancellationToken).ConfigureAwait(false);
            var isNew = found.Count == 0;
            member = isNew
                ? await registrar.RegisterAsync(request.Person, tenant, hash, cancellationToken).ConfigureAwait(false)
                : found[0];

            var membership = await MembershipForAsync(member, form, cancellationToken).ConfigureAwait(false);
            var application = new AssociationEnrolmentApplication
            {
                FormId = form.Id,
                MemberId = member.Id,
                MembershipId = membership.Id,
                PayloadProtected = protector.Protect(JsonSerializer.Serialize(new { person = request.Person, extra = request.Extra, privacy_accepted_at = now })),
                TrackingHash = PortalTokenService.HashToken(trackingCode),
                SubmittedIp = request.IpAddress,
            };
            await applications.AddAsync(application, cancellationToken).ConfigureAwait(false);
            await StoreUploadsAsync(application.Id, tenant, formDocuments, request.Uploads, cancellationToken).ConfigureAwait(false);

            // Data sent to a public form never changes an existing person: a known tax code waits for the staff.
            if (isNew)
            {
                var type = await membershipTypes.GetByIdAsync(form.MembershipTypeId, cancellationToken).ConfigureAwait(false)
                    ?? throw AssociationErrors.NotFound("Membership type not found.");
                if (string.Equals(form.ApprovalMode, AssociationEnrolmentForm.BoardApproval, StringComparison.Ordinal) || type.RequiresBoardDecision)
                {
                    application.Status = AssociationEnrolmentApplication.PendingBoardStatus;
                    application.DecisionReference = await boardAgenda.AddApplicationAsync(
                        application.Id,
                        $"{request.Person.FirstName} {request.Person.LastName}".Trim(),
                        cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    await activator.ActivateAsync(membership, type, member, cancellationToken).ConfigureAwait(false);
                    application.Status = AssociationEnrolmentApplication.ApprovedStatus;
                    application.DecidedAt = now;
                    application.DecisionReference = "automatic";
                    approved = true;
                }
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        if (approved)
        {
            await areaLinks.SendAsync(member, cancellationToken).ConfigureAwait(false);
        }
        else if (!string.IsNullOrWhiteSpace(request.Person.Email))
        {
            await AcknowledgeAsync(request.Person.Email, form.Title, cancellationToken).ConfigureAwait(false);
        }

        return new SubmitEnrolmentResultDto(trackingCode, Received: true);
    }

    private async Task AcknowledgeAsync(string email, string title, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["title"] = title };
        var subject = await translator.TranslateAsync("associations.mail.application_subject", cancellationToken: cancellationToken).ConfigureAwait(false)
            ?? "We received your application";
        var line = await translator.TranslateAsync("associations.mail.application_line", parameters: parameters, cancellationToken: cancellationToken).ConfigureAwait(false)
            ?? $"We received your application for \"{title}\". We will write to you when it has been examined.";
        await mailer.SendAsync(email, subject, line, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AssociationMembership> MembershipForAsync(AssociationMember member, AssociationEnrolmentForm form, CancellationToken cancellationToken)
    {
        var current = await memberships.ListAsync(
            m => m.MemberId == member.Id && m.YearId == form.YearId && m.MembershipTypeId == form.MembershipTypeId,
            cancellationToken).ConfigureAwait(false);
        var open = current.FirstOrDefault(m => !ClosedStatuses.Contains(m.Status, StringComparer.Ordinal));
        if (open is not null)
        {
            return open;
        }

        var year = await years.GetByIdAsync(form.YearId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Associative year not found.");
        var membership = new AssociationMembership
        {
            MemberId = member.Id,
            YearId = year.Id,
            MembershipTypeId = form.MembershipTypeId,
            ValidFrom = year.StartsOn,
            ValidTo = year.EndsOn,
        };
        await memberships.AddAsync(membership, cancellationToken).ConfigureAwait(false);
        return membership;
    }

    private async Task StoreUploadsAsync(
        Guid applicationId,
        Tenant tenant,
        IReadOnlyList<AssociationEnrolmentFormDocument> formDocuments,
        IReadOnlyList<EnrolmentUploadInput> inputs,
        CancellationToken cancellationToken)
    {
        foreach (var document in formDocuments.Where(d => !string.Equals(d.Mode, AssociationEnrolmentFormDocument.DownloadOnlyMode, StringComparison.Ordinal)))
        {
            var input = inputs.FirstOrDefault(u => u.FormDocumentId == document.Id);
            if (input is null || EnrolmentSubmissionCheck.Recognise(input.Content.Span) is not { } type)
            {
                continue;
            }

            var path = $"tenants/{tenant.Id:N}/associations/enrolment/{applicationId:N}/{Guid.NewGuid():N}.{type.Extension}";
            await files.SaveAsync(path, input.Content, cancellationToken).ConfigureAwait(false);
            var name = Path.GetFileName(input.FileName);
            await uploads.AddAsync(
                new AssociationEnrolmentUpload
                {
                    ApplicationId = applicationId,
                    FormDocumentId = document.Id,
                    Path = path,
                    OriginalName = name.Length > 255 ? name[^255..] : name,
                    MimeType = type.MimeType,
                    Size = input.Content.Length,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }
}
