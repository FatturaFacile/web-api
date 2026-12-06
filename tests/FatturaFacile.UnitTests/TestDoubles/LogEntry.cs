// <copyright file="LogEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Logging;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An entry captured by <see cref="RecordingLogger{T}"/>.
/// </summary>
/// <param name="Level">The log level.</param>
/// <param name="EventId">The numeric event identifier.</param>
/// <param name="Message">The formatted message.</param>
public sealed record LogEntry(LogLevel Level, int EventId, string Message);
