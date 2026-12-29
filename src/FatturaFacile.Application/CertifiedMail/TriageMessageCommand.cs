// <copyright file="TriageMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Moves a message to a triage status.</summary>
/// <param name="Id">The message.</param>
/// <param name="TriageStatus">The status.</param>
public sealed record TriageMessageCommand(Guid Id, string? TriageStatus) : ICommand<MessageDetailDto>;
