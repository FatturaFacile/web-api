// <copyright file="SaveRecipientCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Registers a recipient, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveRecipientCommand : ICommand<RecipientDto>, ITransactionalRequest
{
    /// <summary>Gets the recipient to change; empty to register one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the linked contact.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> DisplayName { get; init; }

    /// <summary>Gets the regime.</summary>
    public Optional<string?> Regime { get; init; }

    /// <summary>Gets the Codice Fiscale.</summary>
    public Optional<string?> TaxCode { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>Gets the AVS number.</summary>
    public Optional<string?> AvsNumber { get; init; }

    /// <summary>Gets the birth date.</summary>
    public Optional<DateOnly?> BirthDate { get; init; }

    /// <summary>Gets the country of residence.</summary>
    public Optional<string?> CountryOfResidence { get; init; }

    /// <summary>Gets the canton.</summary>
    public Optional<string?> Canton { get; init; }

    /// <summary>Gets the Enasarco mandate.</summary>
    public Optional<string?> EnasarcoMandate { get; init; }

    /// <summary>Gets whether FIRR accrues.</summary>
    public Optional<bool?> FirrEnabled { get; init; }

    /// <summary>Gets whether the work is cultural.</summary>
    public Optional<bool?> IsCulturalSector { get; init; }

    /// <summary>Gets the activity.</summary>
    public Optional<string?> ActivityType { get; init; }

    /// <summary>Gets the CU causal.</summary>
    public Optional<string?> CuCausal { get; init; }

    /// <summary>Gets the income certified from other clients.</summary>
    public Optional<decimal?> ThirdPartyYtdIncome { get; init; }

    /// <summary>Gets the year of the certified income.</summary>
    public Optional<int?> ThirdPartyIncomeYear { get; init; }

    /// <summary>Gets the day of the certification.</summary>
    public Optional<DateOnly?> ThirdPartyDeclaredOn { get; init; }

    /// <summary>Gets whether the recipient can be paid.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
