// <copyright file="DownloadAgreementContractQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Downloads the signed contract of an agreement.</summary>
/// <param name="Id">The agreement.</param>
public sealed record DownloadAgreementContractQuery(Guid Id) : IQuery<AgreementContractFile>;
