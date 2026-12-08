// <copyright file="Utf8StringWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// A text buffer that declares UTF-8: the response is served as UTF-8, and a stylesheet writes the encoding of its
/// writer into the page.
/// </summary>
internal sealed class Utf8StringWriter() : StringWriter(CultureInfo.InvariantCulture)
{
    /// <inheritdoc />
    public override Encoding Encoding => Encoding.UTF8;
}
