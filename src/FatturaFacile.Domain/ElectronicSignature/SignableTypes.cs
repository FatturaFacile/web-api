// <copyright file="SignableTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The kinds of document that can be sent for signature.</summary>
public static class SignableTypes
{
    /// <summary>A sales quote.</summary>
    public const string Quote = "quote";

    /// <summary>A purchase order.</summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>An employment contract.</summary>
    public const string EmploymentContract = "employment_contract";

    /// <summary>A contract agreement.</summary>
    public const string ContractAgreement = "contract_agreement";

    /// <summary>A document of the archive.</summary>
    public const string Document = "document";

    /// <summary>A privacy consent.</summary>
    public const string GdprConsent = "gdpr_consent";

    /// <summary>A file uploaded with the request.</summary>
    public const string Upload = "upload";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Quote, PurchaseOrder, EmploymentContract, ContractAgreement, Document, GdprConsent, Upload];
}
