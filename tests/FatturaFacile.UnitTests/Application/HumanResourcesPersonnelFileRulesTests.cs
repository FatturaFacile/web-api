// <copyright file="HumanResourcesPersonnelFileRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The file and retention rules of the personnel file.</summary>
public sealed class HumanResourcesPersonnelFileRulesTests
{
    /// <summary>The content type follows the extension only when the first bytes agree.</summary>
    /// <param name="name">The file name.</param>
    /// <param name="bytes">The first bytes, in hexadecimal.</param>
    /// <param name="expected">The content type, or null.</param>
    [Theory]
    [InlineData("a.pdf", "255044462D", "application/pdf")]
    [InlineData("a.JPG", "FFD8FFE0", "image/jpeg")]
    [InlineData("a.jpeg", "FFD8FFE1", "image/jpeg")]
    [InlineData("a.png", "89504E47", "image/png")]
    [InlineData("a.doc", "D0CF11E0", "application/msword")]
    [InlineData("a.docx", "504B0304", "application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
    [InlineData("a.odt", "504B0304", "application/vnd.oasis.opendocument.text")]
    [InlineData("a.txt", "41", "text/plain")]
    [InlineData("a.txt", "4100", null)]
    [InlineData("a.txt", "", null)]
    [InlineData("a.pdf", "41", null)]
    [InlineData("a.exe", "4D5A", null)]
    public void ContentType_IsDecidedByExtensionAndContent(string name, string bytes, string? expected) =>
        Assert.Equal(expected, DocumentFileRules.ContentTypeOf(new EmployeeDocumentUpload(name, Convert.FromHexString(bytes))));

    /// <summary>The client path and an over-long name are removed from the file name.</summary>
    [Fact]
    public void FileName_IsReducedToItsBaseName()
    {
        Assert.Equal("a.pdf", DocumentFileRules.NameOf(@"C:\temp/a.pdf"));
        Assert.Equal(255, DocumentFileRules.NameOf(new string('x', 300) + ".pdf").Length);
        Assert.Equal("pdf", DocumentFileRules.ExtensionOf("dir/a.PDF"));
    }

    /// <summary>Only contracts and payslips have a statutory period.</summary>
    [Fact]
    public void StatutoryRetention_CoversContractsAndPayslips()
    {
        var issued = new DateOnly(2026, 3, 1);

        Assert.Equal(new DateOnly(2036, 12, 31), HrDocumentRetention.StatutoryEnd("contract", issued));
        Assert.Equal(new DateOnly(2036, 12, 31), HrDocumentRetention.StatutoryEnd("payslip", issued));
        Assert.Null(HrDocumentRetention.StatutoryEnd("amendment", issued));
        Assert.Null(HrDocumentRetention.StatutoryEnd(null, issued));
    }
}
