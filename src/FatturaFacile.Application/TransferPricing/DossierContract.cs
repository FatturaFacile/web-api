// <copyright file="DossierContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A contract behind the dossier.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="Title">The title.</param>
/// <param name="HasAttachment">Whether the signed contract is attached.</param>
/// <param name="AttachmentPath">The stored path.</param>
public sealed record DossierContract(Guid AgreementId, string ContractCode, string Title, bool HasAttachment, string? AttachmentPath);
