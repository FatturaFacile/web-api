// <copyright file="RegistryCsvReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Associations.RegistryImports;

namespace FatturaFacile.UnitTests.Associations;

/// <summary>Tests of the CSV reading of a registry.</summary>
public sealed class RegistryCsvReaderTests
{
    /// <summary>Semicolons, quotes, line breaks inside quotes and blank lines.</summary>
    [Fact]
    public void Read_HandlesQuotesAndBlankLines()
    {
        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. "First_Name;Last_Name\r\n\"Anna \"\"A\"\"\";\"Verdi;\nRossi\"\r\n\r\nLuca\r\n"u8];

        var rows = RegistryCsvReader.Read(content, 10);

        Assert.Equal(2, rows.Count);
        Assert.Equal("Anna \"A\"", rows[0]["first_name"]);
        Assert.Equal("Verdi;\nRossi", rows[0]["last_name"]);
        Assert.Equal(string.Empty, rows[1]["last_name"]);
    }

    /// <summary>A file that is not UTF-8 is read as Windows-1252, and reading stops after one row too many.</summary>
    [Fact]
    public void Read_FallsBackToWindows1252AndStopsAfterTheLimit()
    {
        byte[] content = [.. "first_name,last_name\nAndr"u8, 0xE9, .. ",A\nB,B\nC,C\n"u8];

        var rows = RegistryCsvReader.Read(content, 1);

        Assert.Equal(2, rows.Count);
        Assert.Equal("Andr\u00e9", rows[0]["first_name"]);
        Assert.Empty(RegistryCsvReader.Read([], 1));
    }
}
