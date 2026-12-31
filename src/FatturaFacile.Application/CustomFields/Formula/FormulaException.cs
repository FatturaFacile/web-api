// <copyright file="FormulaException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Formula;

/// <summary>
/// A formula that does not parse or uses something outside the closed grammar. <see cref="Reason"/> completes the
/// translation key "CUSTOM_FIELDS.ERR.formula_{reason}".
/// </summary>
public sealed class FormulaException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="FormulaException"/> class.</summary>
    public FormulaException()
        : this("bad_node")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FormulaException"/> class.</summary>
    /// <param name="reason">The reason code.</param>
    public FormulaException(string reason)
        : base("The formula is not valid: " + reason + ".")
    {
        Reason = reason;
    }

    /// <summary>Initializes a new instance of the <see cref="FormulaException"/> class.</summary>
    /// <param name="message">The reason code.</param>
    /// <param name="innerException">The cause.</param>
    public FormulaException(string message, Exception innerException)
        : base(message, innerException)
    {
        Reason = message;
    }

    /// <summary>Gets the reason code.</summary>
    public string Reason { get; }
}
