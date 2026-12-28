// <copyright file="DossierDuplicate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A cost that another approved run recharged too.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="SourceReferenceId">The cost.</param>
/// <param name="OtherRunCode">The other run.</param>
public sealed record DossierDuplicate(Guid AgreementId, string ContractCode, string SourceReferenceId, string OtherRunCode);
