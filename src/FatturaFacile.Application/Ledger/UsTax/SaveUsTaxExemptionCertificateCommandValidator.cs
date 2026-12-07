// <copyright file="SaveUsTaxExemptionCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Validates <see cref="SaveUsTaxExemptionCertificateCommand"/> (Laravel "UsTaxExemptionCertificateController@store" and
/// "update"): on creation the customer (it must exist in the tenant), the state (two letters), the number and the issue day are
/// required and the expiry is not before the issue day; the jurisdiction must exist in the tenant, the reason must be known and
/// the notes have at most 255 characters. On an update the periods are compared with the stored certificate by the handler.
/// </summary>
public sealed class SaveUsTaxExemptionCertificateCommandValidator : AbstractValidator<SaveUsTaxExemptionCertificateCommand>
{
    private readonly IRepository<Contact> _contacts;
    private readonly IRepository<UsTaxJurisdiction> _jurisdictions;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveUsTaxExemptionCertificateCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="jurisdictions">The jurisdiction repository.</param>
    public SaveUsTaxExemptionCertificateCommandValidator(IRepository<Contact> contacts, IRepository<UsTaxJurisdiction> jurisdictions)
    {
        _contacts = contacts;
        _jurisdictions = jurisdictions;

        _ = When(c => c.Id is null, () =>
        {
            _ = RuleFor(c => c.ContactId.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The contact id field is required.")
                .MustAsync(ContactExistsAsync)
                .WithMessage("The selected contact id is invalid.")
                .OverridePropertyName("contact_id");
            _ = RuleFor(c => c.State.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The state field is required.")
                .StateCode()
                .OverridePropertyName("state");
            _ = RuleFor(c => c.ExpiresOn.Value)
                .Must((command, end) => end is null || command.IssuedOn.Value is not { } start || end >= start)
                .WithMessage("The expires on field must be a date after or equal to issued on.")
                .OverridePropertyName("expires_on");
        });
        _ = RuleFor(c => c.JurisdictionId.Value)
            .MustAsync(JurisdictionExistsAsync)
            .When(c => c.JurisdictionId.Value is not null)
            .WithMessage("The selected jurisdiction id is invalid.")
            .OverridePropertyName("jurisdiction_id");
        _ = When(c => c.Id is null || c.CertificateNumber.HasValue, () =>
            RuleFor(c => c.CertificateNumber.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The certificate number field is required.")
                .AtMost(UsTaxExemptionCertificate.NumberMaxLength, "certificate number")
                .OverridePropertyName("certificate_number"));
        _ = RuleFor(c => c.Reason.Value)
            .Must(UsTaxVocabulary.IsReason)
            .When(c => c.Reason.HasValue)
            .WithMessage("The selected reason is invalid.")
            .OverridePropertyName("reason");
        _ = When(c => c.Id is null || c.IssuedOn.HasValue, () =>
            RuleFor(c => c.IssuedOn.Value)
                .NotNull()
                .WithMessage("The issued on field is required.")
                .OverridePropertyName("issued_on"));
        _ = RuleFor(c => c.IsActive.Value)
            .NotNull()
            .When(c => c.IsActive.HasValue)
            .WithMessage("The is active field must be true or false.")
            .OverridePropertyName("is_active");
        _ = RuleFor(c => c.Notes.Value).AtMost(UsTaxExemptionCertificate.NotesMaxLength, "notes").OverridePropertyName("notes");
    }

    private Task<bool> ContactExistsAsync(Guid? contactId, CancellationToken cancellationToken) =>
        _contacts.AnyAsync(c => c.Id == contactId, cancellationToken);

    private Task<bool> JurisdictionExistsAsync(Guid? jurisdictionId, CancellationToken cancellationToken) =>
        _jurisdictions.AnyAsync(j => j.Id == jurisdictionId, cancellationToken);
}
