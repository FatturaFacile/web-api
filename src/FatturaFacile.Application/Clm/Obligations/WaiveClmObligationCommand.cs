// <copyright file="WaiveClmObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Waives an obligation: it is closed without being fulfilled and spawns no next occurrence.
/// </summary>
/// <param name="Id">The obligation.</param>
/// <param name="CompletionNotes">The closing notes, or null.</param>
public sealed record WaiveClmObligationCommand(Guid Id, string? CompletionNotes) : ICommand<ClmObligationDto>, ITransactionalRequest;
