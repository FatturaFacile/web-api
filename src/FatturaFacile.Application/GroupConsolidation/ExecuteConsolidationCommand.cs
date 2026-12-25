// <copyright file="ExecuteConsolidationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Runs the consolidation.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="Finalize">Whether to finalize after the run.</param>
/// <param name="TranslateOnly">Whether to stop after the translation.</param>
public sealed record ExecuteConsolidationCommand(Guid PerimeterId, bool Finalize, bool TranslateOnly)
    : ICommand<ExecutionResultDto>, ITransactionalRequest;
