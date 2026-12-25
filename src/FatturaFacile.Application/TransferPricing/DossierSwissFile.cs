// <copyright file="DossierSwissFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The Swiss ESTV benefit test dossier.</summary>
/// <param name="BenefitTest">The benefit tests.</param>
/// <param name="ServiceDelivery">The proof of delivery.</param>
/// <param name="DuplicateServices">The costs recharged twice.</param>
/// <param name="ArmLengthDefense">The arm's length defense.</param>
/// <param name="WithholdingTaxRisk">The withholding tax at risk.</param>
public sealed record DossierSwissFile(
    IReadOnlyList<DossierBenefitTest> BenefitTest,
    IReadOnlyList<DossierDelivery> ServiceDelivery,
    IReadOnlyList<DossierDuplicate> DuplicateServices,
    IReadOnlyList<DossierDefense> ArmLengthDefense,
    DossierWithholdingRisk WithholdingTaxRisk);
