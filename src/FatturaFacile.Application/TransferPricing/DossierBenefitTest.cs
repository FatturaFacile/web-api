// <copyright file="DossierBenefitTest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The benefit test of an agreement.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="Description">The described benefit.</param>
/// <param name="Verified">Whether it was verified.</param>
/// <param name="Checklist">The checklist.</param>
public sealed record DossierBenefitTest(Guid AgreementId, string ContractCode, string? Description, bool Verified, IReadOnlyList<BenefitCheckDto> Checklist);
