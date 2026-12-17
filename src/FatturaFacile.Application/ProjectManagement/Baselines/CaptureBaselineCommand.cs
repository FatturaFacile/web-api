// <copyright file="CaptureBaselineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Freezes the current WBS of an open project.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Name">The optional name.</param>
public sealed record CaptureBaselineCommand(Guid ProjectId, string? Name) : ICommand<WbsBaselineDto>, ITransactionalRequest;
