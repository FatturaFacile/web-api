// <copyright file="BomCycleException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The bills of materials are not a directed acyclic graph.</summary>
public sealed class BomCycleException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="BomCycleException"/> class.</summary>
    public BomCycleException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BomCycleException"/> class.</summary>
    /// <param name="message">The message.</param>
    public BomCycleException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BomCycleException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public BomCycleException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
