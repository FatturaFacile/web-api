// <copyright file="TaxVstPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Api.TaxPayments;

/// <summary>Reads the bodies of the Verrechnungssteuer requests.</summary>
public static class TaxVstPayload
{
    /// <summary>Reads the body of a preview.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewTaxVstQuery> PreviewAsync(JsonElement body, IValidator<PreviewTaxVstQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewTaxVstQuery
        {
            GrossAmount = reader.ReadDecimal(body, "gross_amount").Value,
            DueDate = reader.ReadDateOnly(body, "due_date").Value,
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of a new declaration.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTaxVstDeclarationCommand> DeclarationAsync(JsonElement body, IValidator<CreateTaxVstDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTaxVstDeclarationCommand
        {
            FormCode = reader.ReadString(body, "form_code").Value,
            TaxYear = reader.ReadInt(body, "tax_year").Value,
            BenefitType = reader.ReadString(body, "benefit_type").Value,
            BeneficiaryName = reader.ReadString(body, "beneficiary_name").Value,
            BeneficiaryCountry = reader.ReadString(body, "beneficiary_country").Value,
            ResolutionDate = reader.ReadDateOnly(body, "resolution_date").Value,
            DueDate = reader.ReadDateOnly(body, "due_date").Value,
            GrossAmount = reader.ReadDecimal(body, "gross_amount").Value,
            FormData = reader.ReadStructure(body, "form_data").Value?.GetRawText(),
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a new refund claim.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTaxVstRefundClaimCommand> ClaimAsync(JsonElement body, IValidator<CreateTaxVstRefundClaimCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTaxVstRefundClaimCommand
        {
            DeclarationId = reader.ReadGuid(body, "declaration_id").Value,
            ClaimantName = reader.ReadString(body, "claimant_name").Value,
            ClaimYear = reader.ReadInt(body, "claim_year").Value,
            DueDate = reader.ReadDateOnly(body, "due_date").Value,
            GrossIncome = reader.ReadDecimal(body, "gross_income").Value,
            WithheldAmount = reader.ReadDecimal(body, "withheld_amount").Value,
            FormData = reader.ReadStructure(body, "form_data").Value?.GetRawText(),
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a tax payment.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PayTaxVstDeclarationCommand> PaymentAsync(Guid id, JsonElement body, IValidator<PayTaxVstDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PayTaxVstDeclarationCommand
        {
            Id = id,
            PaidOn = reader.ReadDateOnly(body, "paid_on").Value,
            Amount = reader.ReadDecimal(body, "amount").Value,
            PaymentReference = reader.ReadString(body, "payment_reference").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a received refund.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RefundTaxVstClaimCommand> RefundAsync(Guid id, JsonElement body, IValidator<RefundTaxVstClaimCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RefundTaxVstClaimCommand
        {
            Id = id,
            PaidOn = reader.ReadDateOnly(body, "paid_on").Value,
            Amount = reader.ReadDecimal(body, "amount").Value,
            PaymentReference = reader.ReadString(body, "payment_reference").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
