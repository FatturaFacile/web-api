// <copyright file="SaveAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="SaveAgreementCommand"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="groups">The consolidation groups (read only).</param>
/// <param name="members">The group members (read only).</param>
/// <param name="companies">The companies.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="directory">The entities the user can reach.</param>
/// <param name="views">The agreement views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveAgreementCommandHandler(
    IRepository<TransferPricingAgreement> agreements,
    IRepository<ConsolidationGroup> groups,
    IRepository<ConsolidationMember> members,
    IRepository<Company> companies,
    IRepository<Contact> contacts,
    ConsolidationTenantDirectory directory,
    AgreementViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveAgreementCommand, AgreementDto>
{
    /// <inheritdoc/>
    public Task<AgreementDto> Handle(SaveAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SaveAgreementCommand request, TransferPricingAgreement agreement)
    {
        agreement.GroupId = request.GroupId.Or(agreement.GroupId);
        agreement.ProviderCompanyId = request.ProviderCompanyId.Or(agreement.ProviderCompanyId);
        agreement.RecipientCompanyId = request.RecipientCompanyId.Or(agreement.RecipientCompanyId);
        agreement.RecipientTenantId = request.RecipientTenantId.Value ?? agreement.RecipientTenantId;
        agreement.RecipientContactId = request.RecipientContactId.Or(agreement.RecipientContactId);
        agreement.ContractCode = request.ContractCode.Value ?? agreement.ContractCode;
        agreement.Title = request.Title.Value ?? agreement.Title;
        agreement.ServiceCategory = request.ServiceCategory.Value ?? agreement.ServiceCategory;
        agreement.TpMethod = request.TpMethod.Value ?? agreement.TpMethod;
        agreement.MarkupPercentage = request.MarkupPercentage.Value ?? agreement.MarkupPercentage;
        agreement.AllocationDriver = request.AllocationDriver.Value ?? agreement.AllocationDriver;
        if (request.DriverCertifiedValues.HasValue)
        {
            var driver = request.DriverCertifiedValues.Value;
            agreement.DriverCertifiedValues = driver is null
                ? null
                : new DriverCertification(driver.Value, driver.CertifiedBy, driver.CertifiedAt, driver.Period, driver.Source);
        }

        agreement.BenefitTestDescription = request.BenefitTestDescription.Or(agreement.BenefitTestDescription);
        if (request.SharedCostCenterIds.HasValue)
        {
            agreement.SharedCostCenterIds = request.SharedCostCenterIds.Value is { } ids ? [.. ids.Select(i => i!.Value).Distinct()] : null;
        }

        if (request.ClassificationRules.HasValue)
        {
            agreement.ClassificationRules = request.ClassificationRules.Value is { } rules
                ? [.. rules.Select(r => new CostClassificationRule(r.Match, r.Classification))]
                : null;
        }

        agreement.Currency = request.Currency.Value ?? agreement.Currency;
        agreement.VatRate = request.VatRate.Value ?? agreement.VatRate;
        agreement.JurisdictionAxis = request.JurisdictionAxis.Value ?? agreement.JurisdictionAxis;
        agreement.EffectiveFrom = request.EffectiveFrom.Value ?? agreement.EffectiveFrom;
        agreement.EffectiveTo = request.EffectiveTo.Or(agreement.EffectiveTo);
        agreement.Notes = request.Notes.Or(agreement.Notes);
    }

    private async Task<AgreementDto> HandleCoreAsync(SaveAgreementCommand request, CancellationToken cancellationToken)
    {
        var existing = request.Id is { } id ? await views.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var agreement = existing ?? new TransferPricingAgreement
        {
            ProviderTenantId = directory.ActiveTenantId!.Value,
            BenefitTestChecklist = [.. TransferPricingVocabulary.BenefitChecklist.Select(k => new BenefitCheck(k, Checked: false, EvidenceNote: null))],
        };
        Apply(request, agreement);
        await EnsureValidAsync(request, agreement, cancellationToken).ConfigureAwait(false);

        if (existing is null)
        {
            await agreements.AddAsync(agreement, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            agreements.Update(agreement);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(agreement, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureValidAsync(SaveAgreementCommand request, TransferPricingAgreement agreement, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var own = agreement.Id;
        var code = agreement.ContractCode;
        if (request.ContractCode.HasValue && await agreements.AnyAsync(a => a.ContractCode == code && a.Id != own, cancellationToken).ConfigureAwait(false))
        {
            errors["contract_code"] = ["The contract code has already been taken."];
        }

        if (request.RecipientTenantId.Value is { } recipient && !await IsRecipientAsync(recipient, cancellationToken).ConfigureAwait(false))
        {
            errors["recipient_tenant_id"] = ["The selected recipient tenant id is invalid."];
        }

        if (request.GroupId.Value is { } groupId && !await groups.AnyAsync(g => g.Id == groupId, cancellationToken).ConfigureAwait(false))
        {
            errors["group_id"] = ["The selected group id is invalid."];
        }

        if (request.ProviderCompanyId.Value is { } companyId && !await companies.AnyAsync(c => c.Id == companyId, cancellationToken).ConfigureAwait(false))
        {
            errors["provider_company_id"] = ["The selected provider company id is invalid."];
        }

        if (request.RecipientContactId.Value is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            errors["recipient_contact_id"] = ["The selected recipient contact id is invalid."];
        }

        if (agreement.EffectiveTo < agreement.EffectiveFrom)
        {
            errors["effective_to"] = ["The effective to field must be a date after or equal to effective from."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    /// <summary>Another entity of a group of the active tenant, or one the user can reach: an arbitrary tenant would reveal its name.</summary>
    /// <param name="tenantId">The candidate recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether it can be the recipient.</returns>
    private async Task<bool> IsRecipientAsync(Guid tenantId, CancellationToken cancellationToken) =>
        tenantId != directory.ActiveTenantId
        && (await members.AnyAsync(m => m.MemberTenantId == tenantId, cancellationToken).ConfigureAwait(false)
            || await directory.IsAccessibleAsync(tenantId, cancellationToken).ConfigureAwait(false));
}
