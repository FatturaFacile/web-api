// <copyright file="ResolveDeadlineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Marks a deadline as resolved.
/// </summary>
/// <param name="Id">The deadline.</param>
/// <param name="ResolutionNote">Optional note.</param>
public sealed record ResolveDeadlineCommand(
    Guid Id,
    string? ResolutionNote) : ICommand<DeadlineDto>;
