// <copyright file="RunDueSnapshotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Takes the due snapshot of a saved query with the rights of its owner.</summary>
/// <param name="Id">The saved query.</param>
public sealed record RunDueSnapshotCommand(Guid Id) : ICommand<bool>;
