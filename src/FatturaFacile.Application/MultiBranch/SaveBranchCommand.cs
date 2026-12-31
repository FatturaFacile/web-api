// <copyright file="SaveBranchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Creates a branch, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveBranchCommand : ICommand<CompanyBranchDto>, ITransactionalRequest
{
    /// <summary>Gets the branch to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> BranchCode { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the branch type code.</summary>
    public Optional<string?> BranchType { get; init; }

    /// <summary>Gets the BUR / REE number.</summary>
    public Optional<string?> BurReeEstablishmentId { get; init; }

    /// <summary>Gets the ZEFIX UID.</summary>
    public Optional<string?> ZefixBranchUid { get; init; }

    /// <summary>Gets the canton.</summary>
    public Optional<string?> CantonCode { get; init; }

    /// <summary>Gets the language of the documents.</summary>
    public Optional<string?> DefaultLanguage { get; init; }

    /// <summary>Gets the QR-IBAN.</summary>
    public Optional<string?> QrIban { get; init; }

    /// <summary>Gets the bank account of the QR-IBAN.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the REA province.</summary>
    public Optional<string?> ReaOfficeProvince { get; init; }

    /// <summary>Gets the REA local unit number.</summary>
    public Optional<string?> ReaLocalUnitNumber { get; init; }

    /// <summary>Gets the separate VAT activity.</summary>
    public Optional<Guid?> SeparateVatActivityArt36Id { get; init; }

    /// <summary>Gets the default warehouse.</summary>
    public Optional<Guid?> DefaultWarehouseId { get; init; }

    /// <summary>Gets the default bank account.</summary>
    public Optional<Guid?> DefaultBankAccountId { get; init; }

    /// <summary>Gets the default geographic price list.</summary>
    public Optional<Guid?> DefaultGeoPriceListId { get; init; }

    /// <summary>Gets the street.</summary>
    public Optional<string?> AddressStreet { get; init; }

    /// <summary>Gets the city.</summary>
    public Optional<string?> AddressCity { get; init; }

    /// <summary>Gets the postal code.</summary>
    public Optional<string?> AddressPostalCode { get; init; }

    /// <summary>Gets the country.</summary>
    public Optional<string?> AddressCountry { get; init; }

    /// <summary>Gets the header HTML.</summary>
    public Optional<string?> LetterheadHeaderHtml { get; init; }

    /// <summary>Gets the footer HTML.</summary>
    public Optional<string?> LetterheadFooterHtml { get; init; }

    /// <summary>Gets the logo media.</summary>
    public Optional<Guid?> LogoMediaId { get; init; }

    /// <summary>Gets whether the branch is active.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets whether the branch is the headquarters.</summary>
    public Optional<bool?> IsHeadquarters { get; init; }
}
