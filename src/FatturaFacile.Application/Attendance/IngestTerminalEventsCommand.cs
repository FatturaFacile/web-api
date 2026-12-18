// <copyright file="IngestTerminalEventsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Ingests a batch of swipes from a hardware terminal (up to 500, idempotent by external id). The terminal proves itself with the token of
/// its site; every swipe is judged on its own.
/// </summary>
/// <param name="Token">The token of the terminal, "&lt;site id&gt;.&lt;secret&gt;".</param>
/// <param name="Events">The swipes.</param>
public sealed record IngestTerminalEventsCommand(string? Token, IReadOnlyList<AttTerminalSwipe> Events) : ICommand<AttTerminalBatchDto>, ITransactionalRequest;
