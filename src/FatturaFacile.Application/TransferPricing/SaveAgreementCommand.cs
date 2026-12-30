// <copyright file="SaveAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// Registers an agreement, or changes one; a field that is not sent keeps its value. The provider is always the active entity; the status, the
/// benefit test and the contract file have their own actions.
/// </summary>
public sealed record SaveAgreementCommand : ICommand<AgreementDto>, ITransactionalRequest
{
    /// <summary>Gets the agreement to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the consolidation group.</summary>
    public Optional<Guid?> GroupId { get; init; }

    /// <summary>Gets the company of the provider.</summary>
    public Optional<Guid?> ProviderCompanyId { get; init; }

    /// <summary>Gets the company of the recipient.</summary>
    public Optional<Guid?> RecipientCompanyId { get; init; }

    /// <summary>Gets the recipient entity.</summary>
    public Optional<Guid?> RecipientTenantId { get; init; }

    /// <summary>Gets the contact of the recipient.</summary>
    public Optional<Guid?> RecipientContactId { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> ContractCode { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the service category.</summary>
    public Optional<string?> ServiceCategory { get; init; }

    /// <summary>Gets the OECD method.</summary>
    public Optional<string?> TpMethod { get; init; }

    /// <summary>Gets the mark-up percentage.</summary>
    public Optional<decimal?> MarkupPercentage { get; init; }

    /// <summary>Gets the allocation driver.</summary>
    public Optional<string?> AllocationDriver { get; init; }

    /// <summary>Gets the certified value of the driver.</summary>
    public Optional<DriverCertificationDto?> DriverCertifiedValues { get; init; }

    /// <summary>Gets the description of the benefit.</summary>
    public Optional<string?> BenefitTestDescription { get; init; }

    /// <summary>Gets the shared cost centers.</summary>
    public Optional<IReadOnlyList<Guid?>?> SharedCostCenterIds { get; init; }

    /// <summary>Gets the classification rules.</summary>
    public Optional<IReadOnlyList<ClassificationRuleDto>?> ClassificationRules { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public Optional<decimal?> VatRate { get; init; }

    /// <summary>Gets the cross-border axis.</summary>
    public Optional<string?> JurisdictionAxis { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> EffectiveTo { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
