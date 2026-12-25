// <copyright file="TaxPaymentListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The grid columns of the lists of the module.</summary>
public static class TaxPaymentListings
{
    /// <summary>Gets the columns of the credits.</summary>
    public static GridColumnMap<TaxCredit> Credits { get; } = new GridColumnMap<TaxCredit>()
        .Add("id", x => x.Id)
        .Add("tax_code", x => x.TaxCode)
        .Add("credit_type", x => x.CreditType)
        .Add("credit_year", x => x.CreditYear)
        .Add("description", x => x.Description)
        .Add("source", x => x.Source);

    /// <summary>Gets the columns of the F24 delegations.</summary>
    public static GridColumnMap<TaxF24Delegation> Delegations { get; } = new GridColumnMap<TaxF24Delegation>()
        .Add("id", x => x.Id)
        .Add("reference", x => x.Reference)
        .Add("model_type", x => x.ModelType)
        .Add("payment_due_date", x => x.PaymentDueDate)
        .Add("taxpayer_name", x => x.TaxpayerName)
        .Add("status", x => x.Status)
        .Add("transmission_channel", x => x.TransmissionChannel)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the Verrechnungssteuer declarations.</summary>
    public static GridColumnMap<TaxVstDeclaration> VstDeclarations { get; } = new GridColumnMap<TaxVstDeclaration>()
        .Add("id", x => x.Id)
        .Add("form_code", x => x.FormCode)
        .Add("tax_year", x => x.TaxYear)
        .Add("benefit_type", x => x.BenefitType)
        .Add("beneficiary_name", x => x.BeneficiaryName)
        .Add("due_date", x => x.DueDate)
        .Add("payment_deadline", x => x.PaymentDeadline)
        .Add("status", x => x.Status);

    /// <summary>Gets the columns of the Verrechnungssteuer refund claims.</summary>
    public static GridColumnMap<TaxVstRefundClaim> VstRefundClaims { get; } = new GridColumnMap<TaxVstRefundClaim>()
        .Add("id", x => x.Id)
        .Add("claimant_name", x => x.ClaimantName)
        .Add("claim_year", x => x.ClaimYear)
        .Add("due_date", x => x.DueDate)
        .Add("claim_deadline", x => x.ClaimDeadline)
        .Add("status", x => x.Status);

    /// <summary>Gets the columns of the Swiss installment plans.</summary>
    public static GridColumnMap<TaxSwissSchedule> SwissSchedules { get; } = new GridColumnMap<TaxSwissSchedule>()
        .Add("id", x => x.Id)
        .Add("tax_year", x => x.TaxYear)
        .Add("canton_code", x => x.CantonCode)
        .Add("authority_level", x => x.AuthorityLevel)
        .Add("vat_method", x => x.VatMethod)
        .Add("created_at", x => x.CreatedAt);
}
