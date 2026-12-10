// <copyright file="GetIntegrityStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// Reads the integrity status of the audit ledger: the latest verification, the tail of the chain and the latest checkpoints.
/// </summary>
public sealed record GetIntegrityStatusQuery : IQuery<AuditIntegrityStatusDto>;
