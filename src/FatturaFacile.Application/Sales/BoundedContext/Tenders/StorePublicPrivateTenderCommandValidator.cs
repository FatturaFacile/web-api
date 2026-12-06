// <copyright file="StorePublicPrivateTenderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Tenders;

/// <summary>
/// Validates <see cref="StorePublicPrivateTenderCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class StorePublicPrivateTenderCommandValidator : AbstractValidator<StorePublicPrivateTenderCommand>
{
    private static readonly string[] PipelineStageValues = ["scouted", "submitted", "awarded", "contract_converted", "lost"];

    /// <summary>
    /// Initializes a new instance of the <see cref="StorePublicPrivateTenderCommandValidator"/> class.
    /// </summary>
    public StorePublicPrivateTenderCommandValidator()
    {
        this.OptionalText(c => c.TenderCode.Value, "tender_code", 40);
        this.RequiredText(c => c.Title.Value, "title", 180);
        this.RequiredChoice(c => c.ProcurementFramework.Value, "procurement_framework", TenderProcurementFrameworks.Values);
        this.RequiredText(c => c.ContractingAuthority.Value, "contracting_authority", 180);
        this.OptionalText(c => c.CigCode.Value, "cig_code", 24);
        this.OptionalText(c => c.CupCode.Value, "cup_code", 24);
        this.OptionalText(c => c.SoaCategory.Value, "soa_category", 32);
        this.OptionalText(c => c.EdgueStatus.Value, "edgue_status", 32);
        this.OptionalText(c => c.FvoePassoeRef.Value, "fvoe_passoe_ref", 64);
        this.OptionalText(c => c.AdminEnvelopeStatus.Value, "admin_envelope_status", 32);
        this.OptionalNumber(c => c.TechnicalEnvelopeScore.Value, "technical_envelope_score", min: 0m, max: 70m);
        this.OptionalNumber(c => c.EconomicEnvelopeScore.Value, "economic_envelope_score", min: 0m, max: 30m);
        this.RequiredNumber(c => c.BidAmount.Value, "bid_amount", min: 0m, max: null);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalChoice(c => c.PipelineStage.Value, "pipeline_stage", PipelineStageValues);
    }
}
