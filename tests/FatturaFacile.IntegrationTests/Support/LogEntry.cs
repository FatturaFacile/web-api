// <copyright file="LogEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Logging;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// One message a <see cref="RecordingLogger{T}"/> received.
/// </summary>
/// <param name="Level">The level.</param>
/// <param name="EventId">The event identifier.</param>
/// <param name="Message">The formatted message.</param>
public sealed record LogEntry(LogLevel Level, int EventId, string Message);
