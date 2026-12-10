// <copyright file="VerifyAuditIntegrityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// Verifies the whole audit chain of the tenant now. Refused with a conflict while another verification is running.
/// </summary>
public sealed record VerifyAuditIntegrityCommand : ICommand<AuditIntegrityRunDto>, ITransactionalRequest;
