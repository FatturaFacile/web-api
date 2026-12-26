// <copyright file="CreateSnapshotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Takes a snapshot now.</summary>
/// <param name="SourceType">The source type.</param>
/// <param name="SourceId">The source.</param>
public sealed record CreateSnapshotCommand(string? SourceType, Guid? SourceId) : ICommand<SnapshotDto>, ITransactionalRequest;
