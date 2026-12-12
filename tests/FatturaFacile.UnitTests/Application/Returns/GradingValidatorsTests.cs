// <copyright file="GradingValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Returns.Grading;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class GradingValidatorsTests
{
    private static RecordGradingInspectionCommand Valid => new()
    {
        ProductId = Some<Guid?>(Guid.NewGuid()),
        QuantityInspected = Some<decimal?>(1m),
        Grade = Some<string?>(ReturnGrades.GradeA),
        Disposition = Some<string?>(GradingDispositions.RestockPrimary),
        PhotoUrls = Some<IReadOnlyList<string>?>(["https://photos/1.jpg"]),
    };

    [Fact]
    public void GradingInspection_NeedsAProductAQuantityAGradeADispositionAndPhotos()
    {
        var validator = new RecordGradingInspectionCommandValidator();

        Assert.True(validator.Validate(Valid).IsValid);
        Assert.Equal(["disposition", "grade", "photo_urls", "product_id", "quantity_inspected"], Keys(validator.Validate(new RecordGradingInspectionCommand())));
        Assert.Equal(["grade", "quantity_inspected"], Keys(validator.Validate(Valid with { Grade = Some<string?>("grade_z"), QuantityInspected = Some<decimal?>(0m) })));
        Assert.Equal(["disposition"], Keys(validator.Validate(Valid with { Disposition = Some<string?>("burn") })));
        Assert.Equal(["quantity_inspected"], Keys(validator.Validate(Valid with { QuantityInspected = Some<decimal?>(RecordGradingInspectionCommandValidator.MaxQuantity + 1m) })));
    }

    [Fact]
    public void GradingPhotos_AreMandatory()
    {
        var validator = new RecordGradingInspectionCommandValidator();

        Assert.Equal(["photo_urls"], Keys(validator.Validate(Valid with { PhotoUrls = Some<IReadOnlyList<string>?>(null) })));
        Assert.Equal(["photo_urls"], Keys(validator.Validate(Valid with { PhotoUrls = Some<IReadOnlyList<string>?>([]) })));
        Assert.Equal(["photo_urls.0", "photo_urls.2"], Keys(validator.Validate(Valid with { PhotoUrls = Some<IReadOnlyList<string>?>([" ", "https://photos/2.jpg", new string('u', ReturnPhotoUrls.MaxLength + 1)]) })));
    }

    [Fact]
    public void GradingFields_AreChecked()
    {
        var validator = new RecordGradingInspectionCommandValidator();
        var filled = Valid with
        {
            CustomerReturnId = Some<Guid?>(Guid.NewGuid()),
            CustomerReturnLineId = Some<Guid?>(Guid.NewGuid()),
            RmaId = Some<Guid?>(Guid.NewGuid()),
            RmaLineId = Some<Guid?>(Guid.NewGuid()),
            SerialNumber = Some<string?>("SN"),
            LotNumber = Some<string?>("LOT"),
            OriginalUnitCost = Some<decimal?>(50m),
            DevaluationPercent = Some<decimal?>(100m),
            RefurbishmentCost = Some<decimal?>(5m),
            SuggestedSalePrice = Some<decimal?>(80m),
            TargetWarehouseId = Some<Guid?>(Guid.NewGuid()),
            SupplierId = Some<Guid?>(Guid.NewGuid()),
            InspectorNotes = Some<string?>("Notes"),
            WorkOrderStatus = Some<string?>(RefurbishedWorkOrderStatuses.InProgress),
        };

        Assert.True(validator.Validate(filled).IsValid);
        Assert.Equal(["devaluation_percent", "inspector_notes", "lot_number", "original_unit_cost", "refurbishment_cost", "serial_number", "suggested_sale_price", "work_order_status"], Keys(validator.Validate(Valid with
        {
            SerialNumber = Some<string?>(new string('s', ReturnGradingInspection.IdentifierMaxLength + 1)),
            LotNumber = Some<string?>(new string('l', ReturnGradingInspection.IdentifierMaxLength + 1)),
            OriginalUnitCost = Some<decimal?>(-1m),
            DevaluationPercent = Some<decimal?>(101m),
            RefurbishmentCost = Some<decimal?>(-1m),
            SuggestedSalePrice = Some<decimal?>(-1m),
            InspectorNotes = Some<string?>(new string('n', ReturnGradingInspection.NotesMaxLength + 1)),
            WorkOrderStatus = Some<string?>("done"),
        })));
    }

    [Fact]
    public void WorkOrder_IsChecked()
    {
        var validator = new CompleteWorkOrderCommandValidator();

        Assert.True(validator.Validate(new CompleteWorkOrderCommand { Id = Guid.NewGuid() }).IsValid);
        Assert.True(validator.Validate(new CompleteWorkOrderCommand
        {
            Id = Guid.NewGuid(),
            WorkOrderStatus = Some<string?>(RefurbishedWorkOrderStatuses.Completed),
            RefurbishmentCost = Some<decimal?>(10m),
            SuggestedSalePrice = Some<decimal?>(99m),
            IsAvailable = Some<bool?>(true),
            Notes = Some<string?>("Done"),
        }).IsValid);
        Assert.Equal(["notes", "refurbishment_cost", "suggested_sale_price", "work_order_status"], Keys(validator.Validate(new CompleteWorkOrderCommand
        {
            Id = Guid.NewGuid(),
            WorkOrderStatus = Some<string?>("done"),
            RefurbishmentCost = Some<decimal?>(-1m),
            SuggestedSalePrice = Some<decimal?>(-1m),
            Notes = Some<string?>(new string('n', RefurbishedItem.NotesMaxLength + 1)),
        })));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static string[] Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
