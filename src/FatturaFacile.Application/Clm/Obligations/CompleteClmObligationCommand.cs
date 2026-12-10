// <copyright file="CompleteClmObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Completes an obligation. A recurring obligation spawns its next occurrence.
/// </summary>
/// <param name="Id">The obligation.</param>
/// <param name="EvidenceDocumentId">The evidence document, or null.</param>
/// <param name="CompletionNotes">The closing notes, or null.</param>
public sealed record CompleteClmObligationCommand(Guid Id, Guid? EvidenceDocumentId, string? CompletionNotes)
    : ICommand<ClmObligationDto>, ITransactionalRequest;
