// <copyright file="SyncAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Reads the new messages of a mailbox now.
/// </summary>
/// <param name="Id">The mailbox.</param>
public sealed record SyncAccountCommand(
    Guid Id) : ICommand<SyncSummaryDto>;
