// <copyright file="UnsupportedEventVersionException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// A consumer received a contract version it cannot read, typically because the publisher runs a newer build. The
/// delivery is retried and finally dead-lettered, to be replayed once the consumer is upgraded.
/// </summary>
public sealed class UnsupportedEventVersionException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="UnsupportedEventVersionException"/> class.</summary>
    public UnsupportedEventVersionException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="UnsupportedEventVersionException"/> class.</summary>
    /// <param name="message">The message.</param>
    public UnsupportedEventVersionException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="UnsupportedEventVersionException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public UnsupportedEventVersionException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
