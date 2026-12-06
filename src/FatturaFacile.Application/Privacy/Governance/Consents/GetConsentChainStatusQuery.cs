// <copyright file="GetConsentChainStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Verifies the hash chain of the consent ledger of the tenant.
/// </summary>
public sealed record GetConsentChainStatusQuery : IQuery<ConsentChainStatusDto>;
