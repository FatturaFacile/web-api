// <copyright file="RejectHitlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Hitl;

/// <summary>
/// Rejects an AI result that waits for a human decision; the notes are required (Laravel "HitlController@reject").
/// </summary>
public sealed record RejectHitlCommand : HitlReviewFields, ICommand<AuditLogDto>, ITransactionalRequest;
