// <copyright file="ApproveHitlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Hitl;

/// <summary>
/// Approves an AI result that waits for a human decision (Laravel "HitlController@approve").
/// </summary>
public sealed record ApproveHitlCommand : HitlReviewFields, ICommand<AuditLogDto>, ITransactionalRequest;
