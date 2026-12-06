// <copyright file="ConvertRequisitionsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class ConvertRequisitionsCommandValidatorTests
{
    [Theory]
    [InlineData("po")]
    [InlineData("rfq")]
    public void Validate_AValidConversionPasses(string target) =>
        Assert.True(Validate(Valid(target)).IsValid);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("order")]
    [InlineData("PO")]
    public void Validate_TheTargetIsRfqOrPo(string? target) =>
        Assert.Contains("target_type", Validate(Valid("po") with { TargetType = target }).Errors.Select(e => e.PropertyName));

    [Fact]
    public void Validate_AnOrderNeedsASupplierButAnRfqDoesNot()
    {
        var order = Validate(Valid("po") with { SupplierId = null });
        var rfq = Validate(Valid("rfq") with { SupplierId = null });

        Assert.Equal("supplier_id", Assert.Single(order.Errors).PropertyName);
        Assert.True(rfq.IsValid);
    }

    [Fact]
    public void Validate_TheTitleAndTheNotesHaveALengthLimit()
    {
        var result = Validate(Valid("rfq") with { Title = new string('t', 256), Notes = new string('n', 5001) });

        Assert.Equal(["notes", "title"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(Validate(Valid("rfq") with { Title = new string('t', 255), Notes = new string('n', 5000) }).IsValid);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Validate_AtLeastOneItemIsRequired(bool empty)
    {
        var result = Validate(Valid("po") with { Items = empty ? [] : null });

        Assert.Equal("items", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void Validate_EveryItemNeedsADistinctLineAndAPositiveQuantity()
    {
        var duplicate = Guid.NewGuid();
        IReadOnlyList<ConversionItem> items =
        [
            new(Guid.Empty, 1m),
            new(duplicate, null),
            new(duplicate, 0m),
            new(Guid.NewGuid(), -2m),
        ];

        var result = Validate(Valid("po") with { Items = items });

        Assert.Equal(
            ["items.0.requisition_line_id", "items.1.quantity", "items.2.quantity", "items.2.requisition_line_id", "items.3.quantity"],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    private static ConvertRequisitionsCommand Valid(string target) => new()
    {
        TargetType = target,
        SupplierId = Guid.NewGuid(),
        Items = [new ConversionItem(Guid.NewGuid(), 2m)],
    };

    private static FluentValidation.Results.ValidationResult Validate(ConvertRequisitionsCommand command) =>
        new ConvertRequisitionsCommandValidator().Validate(command);
}
