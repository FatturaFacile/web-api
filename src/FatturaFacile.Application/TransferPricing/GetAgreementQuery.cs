// <copyright file="GetAgreementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Reads an intercompany agreement.</summary>
/// <param name="Id">The agreement.</param>
public sealed record GetAgreementQuery(Guid Id) : IQuery<AgreementDto>;
