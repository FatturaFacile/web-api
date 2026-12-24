// <copyright file="SaveCustomsSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs;

/// <summary>Creates or changes the customs settings; a field that is not sent keeps its value.</summary>
public sealed record SaveCustomsSettingsCommand : ICommand<CustomsSettingsDto>, ITransactionalRequest
{
    /// <summary>Gets the channel.</summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>Gets whether assessment decisions are retrieved daily.</summary>
    public Optional<bool?> AutoRetrieve { get; init; }

    /// <summary>Gets the trader identification number.</summary>
    public Optional<string?> TraderIdentificationNumber { get; init; }

    /// <summary>Gets the declarant number.</summary>
    public Optional<int?> DeclarantNumber { get; init; }

    /// <summary>Gets the declarant name.</summary>
    public Optional<string?> DeclarantName { get; init; }

    /// <summary>Gets the declarant street.</summary>
    public Optional<string?> DeclarantStreet { get; init; }

    /// <summary>Gets the declarant postal code.</summary>
    public Optional<string?> DeclarantPostalCode { get; init; }

    /// <summary>Gets the declarant city.</summary>
    public Optional<string?> DeclarantCity { get; init; }

    /// <summary>Gets the declarant country.</summary>
    public Optional<string?> DeclarantCountry { get; init; }

    /// <summary>Gets the customs account.</summary>
    public Optional<string?> CustomsAccount { get; init; }

    /// <summary>Gets the VAT account at customs.</summary>
    public Optional<string?> VatAccount { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>Gets the receipt role.</summary>
    public Optional<int?> ReceiptRole { get; init; }

    /// <summary>Gets the duty expense account.</summary>
    public Optional<Guid?> DutyExpenseAccountId { get; init; }

    /// <summary>Gets the customs payable account.</summary>
    public Optional<Guid?> CustomsPayableAccountId { get; init; }

    /// <summary>Gets the import VAT account.</summary>
    public Optional<Guid?> ImportVatAccountId { get; init; }
}
