// <copyright file="CreateContractSignatureRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Clauses;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Validates <see cref="CreateContractSignatureRequestCommand"/> (Laravel "StoreSignatureRequestRequest"): the text belongs to
/// the company, the expiry is after today and the e-mail addresses of the signers differ.
/// </summary>
public sealed class CreateContractSignatureRequestCommandValidator : AbstractValidator<CreateContractSignatureRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateContractSignatureRequestCommandValidator"/> class.
    /// </summary>
    /// <param name="versions">The document versions.</param>
    /// <param name="calendar">The calendar of the active tenant.</param>
    public CreateContractSignatureRequestCommandValidator(IRepository<ContractDocumentVersion> versions, ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(versions);
        ArgumentNullException.ThrowIfNull(calendar);
        _ = RuleFor(c => c.DocumentVersionId).NotEmpty();
        _ = RuleFor(c => c.DocumentVersionId)
            .MustAsync(async (id, cancellationToken) => id is null || await versions.AnyAsync(v => v.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected document version is invalid.");
        _ = RuleFor(c => c.Provider).MaximumLength(ContractSignatureRequest.ProviderMaxLength);
        _ = RuleFor(c => c.OrderMode)
            .Must(mode => ContractSignatureOrderModes.All.Contains(mode!, StringComparer.Ordinal))
            .When(c => c.OrderMode is not null)
            .WithMessage("The selected order mode is invalid.");
        _ = RuleFor(c => c.ExpiresOn)
            .MustAsync(async (day, cancellationToken) => day is null || day.Value > await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
            .WithMessage("The expiry must be a date after today.");
        _ = RuleFor(c => c.Signers).NotNull().NotEmpty();
        _ = RuleFor(c => c.Signers)
            .Must(signers => signers!.Count <= ContractAuthoringLimits.MaxSigners)
            .When(c => c.Signers is not null)
            .WithMessage("There can be at most 20 signers.");
        _ = RuleForEach(c => c.Signers).ChildRules(signer =>
        {
            _ = signer.RuleFor(s => s.Name).NotEmpty().MaximumLength(ContractAuthoringLimits.SignerFieldMaxLength);
            _ = signer.RuleFor(s => s.Email).NotEmpty().EmailAddress().MaximumLength(ContractAuthoringLimits.SignerFieldMaxLength);
        });
        _ = RuleFor(c => c.Signers)
            .Must(HaveDistinctEmails)
            .When(c => c.Signers is not null)
            .WithMessage("The signers must have different e-mail addresses.");
    }

    private static bool HaveDistinctEmails(IReadOnlyList<ContractSignerInput>? signers)
    {
        var emails = (signers ?? []).Where(s => !string.IsNullOrWhiteSpace(s.Email)).Select(s => s.Email!.Trim()).ToList();
        return new HashSet<string>(emails, StringComparer.OrdinalIgnoreCase).Count == emails.Count;
    }
}
