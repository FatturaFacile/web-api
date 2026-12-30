// <copyright file="DesignedReportValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Analytics.Designer;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class DesignedReportValidatorTests
{
    [Fact]
    public void Save_ChecksNameDefinitionAndSharing()
    {
        using var spec = JsonDocument.Parse("""{"measures":["net_amount"]}""");
        var validator = new SaveDesignedReportCommandValidator();
        var valid = new SaveDesignedReportCommand(null, "Sales", null, new ReportDocument("sales", spec.RootElement), "private", [], [], false);
        var invalid = new SaveDesignedReportCommand(null, string.Empty, null, new ReportDocument(null, Spec: null), "role_shared", ["BAD ROLE"], ["x"], false);

        Assert.True(validator.Validate(valid).IsValid);
        var keys = validator.Validate(invalid).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        Assert.Superset(new HashSet<string>(["Name", "dataset", "spec", "SharedRoleIds", "SharedWith"], StringComparer.Ordinal), keys);
    }

    [Fact]
    public void RunAndExport_BoundTheirParameters()
    {
        Assert.False(new RunDesignedReportQueryValidator().Validate(new RunDesignedReportQuery(Guid.NewGuid(), 0, 501)).IsValid);
        Assert.True(new RunDesignedReportQueryValidator().Validate(new RunDesignedReportQuery(Guid.NewGuid(), null, null)).IsValid);
        Assert.False(new ExportDesignedReportCommandValidator().Validate(new ExportDesignedReportCommand(Guid.NewGuid(), "exe", "xx")).IsValid);
        Assert.True(new ExportReportCommandValidator().Validate(new ExportReportCommand(new ReportDocument("sales", Spec: null), "xlsx", "it-CH")).IsValid);
    }
}
