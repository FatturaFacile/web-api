// <copyright file="PagoPaIngestValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>The rules the requests that bring a receipt or a flow of the settlement are checked against.</summary>
public sealed class PagoPaIngestValidatorsTests
{
    private static readonly ImportPagoPaFdrFlowCommandValidator FlowValidator = new();
    private static readonly IngestPagoPaRtReceiptCommandValidator ReceiptValidator = new();

    /// <summary>A request with a configuration and a payload passes, with the format given or not.</summary>
    [Fact]
    public void AcceptsAConfigurationAndAPayload()
    {
        Assert.True(FlowValidator.Validate(new ImportPagoPaFdrFlowCommand(Guid.NewGuid(), null, "{}")).IsValid);
        Assert.True(FlowValidator.Validate(new ImportPagoPaFdrFlowCommand(Guid.NewGuid(), "xml", "<a/>")).IsValid);
        Assert.True(ReceiptValidator.Validate(new IngestPagoPaRtReceiptCommand(Guid.NewGuid(), "json", "{}")).IsValid);
    }

    /// <summary>The configuration and the payload are required, and the format is one of the two.</summary>
    [Fact]
    public void RequiresTheConfigurationAndThePayload()
    {
        var flow = Failed(FlowValidator.Validate(new ImportPagoPaFdrFlowCommand(null, "csv", " ")));
        var receipt = Failed(ReceiptValidator.Validate(new IngestPagoPaRtReceiptCommand(null, null, null)));

        Assert.Equal(["config_id", "format", "payload"], flow);
        Assert.Equal(["config_id", "payload"], receipt);
    }

    /// <summary>A payload larger than a file of 5120 kilobytes is refused.</summary>
    [Fact]
    public void RefusesAPayloadThatIsTooLarge()
    {
        var result = ReceiptValidator.Validate(new IngestPagoPaRtReceiptCommand(Guid.NewGuid(), null, new string('x', PagoPaIngestRules.PayloadMaxLength + 1)));

        Assert.Equal(["payload"], Failed(result));
        Assert.Throws<ArgumentNullException>(() => PagoPaIngestRules.Check<string>(null!, null, null, null));
    }

    private static string[] Failed(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
