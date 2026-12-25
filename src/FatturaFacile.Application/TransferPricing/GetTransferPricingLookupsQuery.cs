// <copyright file="GetTransferPricingLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Reads the lookups of the transfer pricing screens.</summary>
public sealed record GetTransferPricingLookupsQuery : IQuery<TransferPricingLookupsDto>;
