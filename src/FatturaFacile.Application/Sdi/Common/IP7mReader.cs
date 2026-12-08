// <copyright file="IP7mReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// Opens a FatturaPA file, plain XML or CAdES ".xml.p7m".
/// </summary>
public interface IP7mReader
{
    /// <summary>
    /// Returns the XML of a file that may or may not be signed. The certificate chain is not checked.
    /// </summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns>The XML and the outcome of the signature check.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The file is neither XML nor a readable envelope.</exception>
    public P7mContent Open(ReadOnlyMemory<byte> content);
}
