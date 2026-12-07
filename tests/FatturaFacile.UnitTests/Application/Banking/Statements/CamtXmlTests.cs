// <copyright file="CamtXmlTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class CamtXmlTests
{
    [Fact]
    public void Load_ParsesXmlAndRejectsBrokenOrDtdContent()
    {
        Assert.Equal("a", CamtXml.Load("<a/>").Root!.Name.LocalName);
        _ = Assert.Throws<BusinessRuleViolationException>(() => CamtXml.Load("<a>"));
        _ = Assert.Throws<BusinessRuleViolationException>(() => CamtXml.Load("<!DOCTYPE a [<!ENTITY x \"y\">]><a>&x;</a>"));
    }

    [Fact]
    public void ChildrenFirstAndText_WalkThePathIgnoringNamespaces()
    {
        var root = XElement.Parse("<r xmlns=\"urn:x\"><a><b> one </b><b>two</b></a><c> </c></r>");

        Assert.Equal(2, CamtXml.Children(root, "a", "b").Count);
        Assert.Equal("two", CamtXml.Children(root, "a", "b")[1].Value);
        Assert.Equal("one", CamtXml.Text(root, "a", "b"));
        Assert.Null(CamtXml.Text(root, "c"));
        Assert.Null(CamtXml.Text(root, "missing"));
        Assert.Null(CamtXml.First(null, "a"));
        Assert.Null(CamtXml.Text(null, "a"));
    }

    [Fact]
    public void NumberAndCents_ParseInvariantAmounts()
    {
        Assert.Equal(1234.5m, CamtXml.Number(new XElement("n", "1234.50")));
        Assert.Equal(0m, CamtXml.Number(new XElement("n", "abc")));
        Assert.Equal(0m, CamtXml.Number(null));
        Assert.Equal(1.01m, CamtXml.Cents(1.005m));
    }

    [Fact]
    public void TruncateAndParseDate_HandleLongAndInvalidText()
    {
        Assert.Equal("abc", CamtXml.Truncate("abcdef", 3));
        Assert.Equal("abc", CamtXml.Truncate("abc", 3));
        Assert.Null(CamtXml.Truncate(null, 3));
        Assert.Equal(new DateOnly(2026, 7, 5), CamtXml.ParseDate("2026-07-05T10:00:00"));
        Assert.Null(CamtXml.ParseDate("05/07/2026"));
        Assert.Null(CamtXml.ParseDate(null));
    }

    [Fact]
    public void Hash_IsStableAndSensitiveToTheParts()
    {
        Assert.Equal(CamtXml.Hash("a", null), CamtXml.Hash("a", string.Empty));
        Assert.NotEqual(CamtXml.Hash("a", "b"), CamtXml.Hash("a", "c"));
        Assert.Equal(64, CamtXml.Hash("a").Length);
    }
}
