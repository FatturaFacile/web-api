// <copyright file="StorePublicPrivateTenderBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Tenders;

/// <summary>
/// Builds a public or private tender bid (Laravel "ProcessPublicPrivateTenderHandler"): an ANAC MePA tender needs a CIG code,
/// the technical and economic envelope scores are capped at 70 and 30 points, and the bid defaults follow the framework.
/// </summary>
public sealed class StorePublicPrivateTenderBuilder : ISbcRecordBuilder<StorePublicPrivateTenderCommand, SbcPublicPrivateTender>
{
    /// <summary>
    /// The code of the refusal of an ANAC MePA tender without a CIG code.
    /// </summary>
    public const string CigRequiredCode = "tender_cig_required";

    private const decimal TechnicalCap = 70m;
    private const decimal EconomicCap = 30m;
    private const decimal DefaultTechnical = 62.5m;
    private const decimal DefaultEconomic = 26m;
    private const decimal DefaultBid = 240_000m;
    private const string Verified = "verified";

    /// <inheritdoc/>
    public Task<SbcPublicPrivateTender> BuildAsync(StorePublicPrivateTenderCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var framework = command.ProcurementFramework.Value!;
        var mepa = string.Equals(framework, TenderProcurementFrameworks.AnacMepaDlgs362023, StringComparison.Ordinal);
        if (mepa && string.IsNullOrWhiteSpace(command.CigCode.Value))
        {
            throw new BusinessRuleViolationException(CigRequiredCode, "ANAC MePA (D.Lgs. 36/2023) tenders require a valid CIG code.");
        }

        var technical = SbcMoney.Round(Math.Clamp(command.TechnicalEnvelopeScore.Value ?? DefaultTechnical, 0m, TechnicalCap), 2);
        var economic = SbcMoney.Round(Math.Clamp(command.EconomicEnvelopeScore.Value ?? DefaultEconomic, 0m, EconomicCap), 2);
        var swiss = string.Equals(framework, TenderProcurementFrameworks.SimapChLapub, StringComparison.Ordinal);
        var tender = new SbcPublicPrivateTender
        {
            DossierId = command.DossierId.Value,
            TenderCode = command.TenderCode.Value ?? SbcCodes.Next("TND-", 6),
            Title = command.Title.Value!,
            ProcurementFramework = framework,
            ContractingAuthority = command.ContractingAuthority.Value ?? "Public Contracting Authority",
            CigCode = command.CigCode.Value,
            CupCode = command.CupCode.Value,
            SoaCategory = command.SoaCategory.Value ?? (mepa ? "OS19-III" : null),
            EdgueStatus = command.EdgueStatus.Value ?? Verified,
            FvoePassoeRef = command.FvoePassoeRef.Value ?? (mepa ? "FVOE-2026-9981" : null),
            QualificationVault = SbcJson.Raw(command.QualificationVault.Value) ?? SbcJson.Write(DefaultVault()),
            AdminEnvelopeStatus = command.AdminEnvelopeStatus.Value ?? Verified,
            TechnicalEnvelopeScore = technical,
            EconomicEnvelopeScore = economic,
            TotalAwardScore = SbcMoney.Round(technical + economic, 2),
            BidAmount = SbcMoney.ToCents(SbcMoney.Normalize(command.BidAmount.Value ?? DefaultBid)),
            Currency = (command.Currency.Value ?? (swiss ? "CHF" : "EUR")).ToUpperInvariant(),
            PipelineStage = command.PipelineStage.Value ?? "awarded",
        };
        return Task.FromResult(tender);
    }

    private static JsonObject DefaultVault() => new()
    {
        ["durc_or_avs_valid"] = true,
        ["iso_9001_certified"] = true,
        ["bid_bond_deposited"] = true,
    };
}
