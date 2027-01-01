// <copyright file="SupplierSelfServiceHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.MasterData;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What a signed-in supplier does about itself; every read and write is limited to its own records.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="store">The repositories.</param>
/// <param name="intake">The document intake.</param>
/// <param name="reader">The reader.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierSelfServiceHandlers(
    SupplierPortalSessions sessions,
    SupplierSelfServiceStore store,
    SupplierDocumentIntake intake,
    SupplierOnboardingReader reader,
    SupplierActivityRecorder activity,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<GetSupplierProfileViewQuery, SupplierPortalProfileDto>,
      IRequestHandler<SubmitPortalDocumentCommand, DocumentSubmissionDto>,
      IRequestHandler<ListOwnProfileChangesQuery, IReadOnlyList<ProfileChangeDto>>,
      IRequestHandler<RequestProfileChangeCommand, ProfileChangeDto>,
      IRequestHandler<SubmitForReviewCommand, SupplierPortalOnboardingDto>,
      IRequestHandler<SubmitRegistrationCommand, RegistrationReceiptDto>
{
    /// <inheritdoc/>
    public Task<SupplierPortalProfileDto> Handle(GetSupplierProfileViewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DocumentSubmissionDto> Handle(SubmitPortalDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ProfileChangeDto>> Handle(ListOwnProfileChangesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ProfileChangeDto> Handle(RequestProfileChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierPortalOnboardingDto> Handle(SubmitForReviewCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RegistrationReceiptDto> Handle(SubmitRegistrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool AcceptsInput(string status) =>
        SupplierPortalVocabulary.IsOneOf(status, SupplierPortalVocabulary.Invited, SupplierPortalVocabulary.RegistrationSubmitted, SupplierPortalVocabulary.DocumentsRequired);

    private async Task<SupplierPortalProfileDto> HandleCoreAsync(GetSupplierProfileViewQuery request, CancellationToken cancellationToken)
    {
        var supplier = (await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false)).Supplier;
        var contact = supplier.ContactId is { } contactId ? await store.Contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) : null;
        var onboarding = await OnboardingAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        var requirements = onboarding is null ? [] : await reader.RequirementsAsync(supplier, onboarding.Country, cancellationToken).ConfigureAwait(false);
        var documents = await store.Documents.ListAsync(d => d.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        var known = requirements.ToDictionary(r => r.Id);
        var showReason = SupplierPortalVocabulary.IsOneOf(onboarding?.Status, SupplierPortalVocabulary.DocumentsRequired, SupplierPortalVocabulary.Rejected);
        return new SupplierPortalProfileDto(
            supplier.Id,
            supplier.CompanyName,
            supplier.VatNumber,
            supplier.QualificationStatus,
            contact?.Email,
            contact?.Phone,
            contact?.Pec,
            contact?.SdiCode,
            onboarding?.Status,
            showReason ? onboarding!.StatusReason : null,
            onboarding is not null && AcceptsInput(onboarding.Status),
            [.. requirements.Select(SupplierOnboardingReader.ToRequirementDto)],
            [.. documents.OrderByDescending(d => d.CreatedAt).Select(d => reader.ToDto(d, known.GetValueOrDefault(d.RequirementId)))])
        {
            FiscalCode = supplier.FiscalCode,
            Country = onboarding?.Country,
            IbanMasked = PartnerText.MaskIban(contact?.Iban),
        };
    }

    private async Task<DocumentSubmissionDto> HandleCoreAsync(SubmitPortalDocumentCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var (submission, requirement) = await intake.AddAsync(identity.Supplier, request.Document, "portal", cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(identity, "DOCUMENT_SUBMITTED", "document", submission.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return reader.ToDto(submission, requirement);
    }

    private async Task<IReadOnlyList<ProfileChangeDto>> HandleCoreAsync(ListOwnProfileChangesQuery request, CancellationToken cancellationToken)
    {
        var supplierId = (await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false)).Supplier.Id;
        var rows = await store.Changes.ListAsync(c => c.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(c => c.CreatedAt).Select(SupplierProfileChangeHandlers.ToDto)];
    }

    private async Task<ProfileChangeDto> HandleCoreAsync(RequestProfileChangeCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        string?[] values = [input.CompanyName, input.Email, input.Phone, input.Pec, input.SdiCode];
        if (values.All(string.IsNullOrWhiteSpace))
        {
            throw SupplierPortalErrors.Invalid("nothing_to_change", "company_name", "Nothing to change was given.");
        }

        var contact = identity.Supplier.ContactId is { } contactId ? await store.Contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) : null;
        var change = new SupplierProfileChange
        {
            SupplierId = identity.Supplier.Id,
            RequestedByUserId = identity.User?.Id,
            PreviousCompanyName = identity.Supplier.CompanyName,
            PreviousEmail = contact?.Email,
            PreviousPhone = contact?.Phone,
            PreviousPec = contact?.Pec,
            PreviousSdiCode = contact?.SdiCode,
            CompanyName = input.CompanyName,
            Email = input.Email,
            Phone = input.Phone,
            Pec = input.Pec,
            SdiCode = input.SdiCode,
            Reason = input.Reason,
            Status = SupplierPortalVocabulary.Pending,
        };
        change.AssignTenant(identity.Supplier.TenantId);
        await store.Changes.AddAsync(change, cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(identity, "PROFILE_CHANGE_REQUESTED", "profile_change", change.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierProfileChangeHandlers.ToDto(change);
    }

    private async Task<SupplierPortalOnboardingDto> HandleCoreAsync(SubmitForReviewCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var supplier = identity.Supplier;
        var onboarding = await OnboardingAsync(supplier.Id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("onboarding");
        if (!AcceptsInput(onboarding.Status))
        {
            throw SupplierPortalErrors.Invalid("transition_not_allowed", "status", "This status change is not possible.");
        }

        var missing = await reader.MissingAsync(supplier, onboarding.Country, acceptedOnly: false, cancellationToken).ConfigureAwait(false);
        if (missing.Count > 0)
        {
            throw SupplierPortalErrors.Invalid("documents_missing", "status", "Mandatory documents are missing.");
        }

        onboarding.DocumentsSubmittedAt = clock.GetUtcNow().UtcDateTime;
        onboarding.ReviewStartedAt = onboarding.DocumentsSubmittedAt;
        onboarding.Status = SupplierPortalVocabulary.UnderReview;
        onboarding.StatusReason = null;
        store.Onboardings.Update(onboarding);
        await activity.SupplierAsync(identity, "ONBOARDING_SUBMITTED", "onboarding", onboarding.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(onboarding, supplier, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RegistrationReceiptDto> HandleCoreAsync(SubmitRegistrationCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var onboarding = await OnboardingAsync(identity.Supplier.Id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("onboarding");
        if (!AcceptsInput(onboarding.Status))
        {
            throw SupplierPortalErrors.Invalid("transition_not_allowed", "status", "This status change is not possible.");
        }

        var input = request.Input;
        var country = input.Country!.ToUpperInvariant();
        var values = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["legal_name"] = input.LegalName,
            ["country"] = country,
            ["vat_number"] = input.VatNumber,
            ["tax_code"] = input.TaxCode,
            ["address_line"] = input.AddressLine,
            ["postal_code"] = input.PostalCode,
            ["city"] = input.City,
            ["contact_name"] = input.ContactName,
            ["contact_email"] = input.ContactEmail,
            ["contact_phone"] = input.ContactPhone,
        };
        onboarding.Registration = JsonSerializer.Serialize(values);
        onboarding.RegistrationSubmittedAt = clock.GetUtcNow().UtcDateTime;
        onboarding.Country = country;
        if (string.Equals(onboarding.Status, SupplierPortalVocabulary.Invited, StringComparison.Ordinal))
        {
            onboarding.Status = SupplierPortalVocabulary.RegistrationSubmitted;
        }

        store.Onboardings.Update(onboarding);
        await activity.SupplierAsync(identity, "SUPPLIER_REGISTRATION_SUBMITTED", "onboarding", onboarding.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RegistrationReceiptDto(onboarding.Status, onboarding.Country);
    }

    private async Task<SupplierPortalOnboarding?> OnboardingAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var rows = await store.Onboardings.ListAsync(o => o.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }
}
