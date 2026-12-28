// <copyright file="SaveRecipientCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="SaveRecipientCommand"/>; the regime is frozen once compensations were posted.</summary>
/// <param name="records">The recipients.</param>
/// <param name="profiles">The recipients, to add one.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveRecipientCommandHandler(
    RecipientRecords records,
    IRepository<RecipientProfile> profiles,
    IRepository<Contact> contacts,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveRecipientCommand, RecipientDto>
{
    /// <inheritdoc/>
    public Task<RecipientDto> Handle(SaveRecipientCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SaveRecipientCommand request, RecipientProfile profile)
    {
        profile.ContactId = request.ContactId.Or(profile.ContactId);
        profile.DisplayName = request.DisplayName.Or(profile.DisplayName) ?? profile.DisplayName;
        profile.Regime = request.Regime.Or(profile.Regime) ?? profile.Regime;
        profile.Jurisdiction = RecipientRegimes.Jurisdiction(profile.Regime);
        profile.TaxCode = request.TaxCode.Or(profile.TaxCode);
        profile.VatNumber = request.VatNumber.Or(profile.VatNumber);
        profile.AvsNumber = request.AvsNumber.Or(profile.AvsNumber);
        profile.BirthDate = request.BirthDate.Or(profile.BirthDate);
        profile.CountryOfResidence = request.CountryOfResidence.Or(profile.CountryOfResidence);
        profile.Canton = request.Canton.Or(profile.Canton);
        profile.EnasarcoMandate = request.EnasarcoMandate.Or(profile.EnasarcoMandate);
        profile.FirrEnabled = request.FirrEnabled.Or(profile.FirrEnabled) ?? profile.FirrEnabled;
        profile.IsCulturalSector = request.IsCulturalSector.Or(profile.IsCulturalSector) ?? profile.IsCulturalSector;
        profile.ActivityType = request.ActivityType.Or(profile.ActivityType);
        profile.CuCausal = request.CuCausal.Or(profile.CuCausal);
        profile.ThirdPartyYtdIncome = request.ThirdPartyYtdIncome.HasValue ? request.ThirdPartyYtdIncome.Value ?? 0m : profile.ThirdPartyYtdIncome;
        profile.ThirdPartyIncomeYear = request.ThirdPartyIncomeYear.Or(profile.ThirdPartyIncomeYear);
        profile.ThirdPartyDeclaredOn = request.ThirdPartyDeclaredOn.Or(profile.ThirdPartyDeclaredOn);
        profile.IsActive = request.IsActive.Or(profile.IsActive) ?? profile.IsActive;
        profile.Notes = request.Notes.Or(profile.Notes);
    }

    private async Task<RecipientDto> HandleCoreAsync(SaveRecipientCommand request, CancellationToken cancellationToken)
    {
        var profile = request.Id is { } id
            ? await records.RequireAsync(id, cancellationToken).ConfigureAwait(false)
            : new RecipientProfile();
        await EnsureReferencesAsync(request, profile.Id, cancellationToken).ConfigureAwait(false);
        if (request.Id is not null && request.Regime.Value is { } regime && !string.Equals(regime, profile.Regime, StringComparison.Ordinal)
            && await records.HasSettlementsAsync(profile.Id, cancellationToken).ConfigureAwait(false))
        {
            throw WithholdingRecipientErrors.RegimeLocked();
        }

        Apply(request, profile);
        if (request.Id is null)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RecipientDto>(profile);
    }

    private async Task EnsureReferencesAsync(SaveRecipientCommand request, Guid profileId, CancellationToken cancellationToken)
    {
        if (request.ContactId.Value is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("contact_id", "The selected contact id is invalid.");
        }

        var taxCode = request.TaxCode.Value;
        if (!string.IsNullOrEmpty(taxCode) && await profiles.AnyAsync(p => p.Id != profileId && p.TaxCode == taxCode, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("tax_code", "The tax code has already been taken.");
        }
    }
}
