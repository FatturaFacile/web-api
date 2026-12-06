// <copyright file="ApplicationOptionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;

namespace FatturaFacile.UnitTests.Application;

public sealed class ApplicationOptionsTests
{
    [Fact]
    public void Defaults_HaveNoLicenseKeys()
    {
        var options = new ApplicationOptions();

        Assert.Null(options.MediatRLicenseKey);
        Assert.Null(options.AutoMapperLicenseKey);
    }
}
