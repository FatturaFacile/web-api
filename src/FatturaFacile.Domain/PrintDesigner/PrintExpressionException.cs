// <copyright file="PrintExpressionException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>Raised when the text of an expression of a template is not valid; the message is the stable reason.</summary>
public sealed class PrintExpressionException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="PrintExpressionException"/> class.</summary>
    public PrintExpressionException()
        : this("invalid")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PrintExpressionException"/> class.</summary>
    /// <param name="reason">The stable reason.</param>
    public PrintExpressionException(string reason)
        : base(reason)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PrintExpressionException"/> class.</summary>
    /// <param name="reason">The stable reason.</param>
    /// <param name="innerException">The cause.</param>
    public PrintExpressionException(string reason, Exception? innerException)
        : base(reason, innerException)
    {
    }
}
