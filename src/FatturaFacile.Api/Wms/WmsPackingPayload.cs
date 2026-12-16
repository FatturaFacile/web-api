// <copyright file="WmsPackingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Wms.PackingWorkbench;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads the JSON bodies of the packing workbench routes, reporting values of the wrong type with the validation errors.
/// </summary>
public static class WmsPackingPayload
{
    /// <summary>Reads the universal scan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ScanPackingCommand> ScanAsync(JsonElement body, IValidator<ScanPackingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ScanPackingCommand { StationId = reader.ReadGuid(body, "station_id"), Barcode = reader.ReadString(body, "barcode") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the ventilation lookup.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<VentilatePackingQuery> VentilateAsync(JsonElement body, IValidator<VentilatePackingQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new VentilatePackingQuery { WaveId = reader.ReadGuid(body, "wave_id"), Barcode = reader.ReadString(body, "barcode") };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a new parcel.</summary>
    /// <param name="sessionId">The session.</param>
    /// <param name="body">The body; empty when absent.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddPackingParcelCommand> AddParcelAsync(Guid sessionId, JsonElement? body, IValidator<AddPackingParcelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddPackingParcelCommand(sessionId) { PackagingTypeCode = reader.ReadString(JsonBody.OrEmpty(body), "packaging_type_code") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a cartonization request.</summary>
    /// <param name="sessionId">The session.</param>
    /// <param name="body">The body; empty when absent.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CartonizePackingSessionCommand> CartonizeAsync(Guid sessionId, JsonElement? body, IValidator<CartonizePackingSessionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var json = JsonBody.OrEmpty(body);
        var command = new CartonizePackingSessionCommand(sessionId)
        {
            Apply = reader.ReadBoolean(json, "apply"),
            ReplaceOpen = reader.ReadBoolean(json, "replace_open"),
            CartonCodes = reader.ReadStringList(json, "carton_codes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the closure of an order.</summary>
    /// <param name="sessionId">The session.</param>
    /// <param name="body">The body; empty when absent.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ClosePackingSessionCommand> CloseSessionAsync(Guid sessionId, JsonElement? body, IValidator<ClosePackingSessionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ClosePackingSessionCommand(sessionId) { LabelFormat = reader.ReadString(JsonBody.OrEmpty(body), "label_format") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the closure of a parcel.</summary>
    /// <param name="parcelId">The parcel.</param>
    /// <param name="body">The body; empty when absent.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ClosePackingParcelCommand> CloseParcelAsync(Guid parcelId, JsonElement? body, IValidator<ClosePackingParcelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ClosePackingParcelCommand(parcelId) { LabelFormat = reader.ReadString(JsonBody.OrEmpty(body), "label_format") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the weight of a parcel.</summary>
    /// <param name="parcelId">The parcel.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordParcelWeightCommand> WeightAsync(Guid parcelId, JsonElement body, IValidator<RecordParcelWeightCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordParcelWeightCommand(parcelId) { Source = reader.ReadString(body, "source"), WeightKg = reader.ReadDecimal(body, "weight_kg") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a parcel.</summary>
    /// <param name="parcelId">The parcel.</param>
    /// <param name="body">The body; empty when absent.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePackingParcelCommand> UpdateParcelAsync(Guid parcelId, JsonElement? body, IValidator<UpdatePackingParcelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var json = JsonBody.OrEmpty(body);
        var change = new ParcelChange
        {
            PackagingTypeCode = reader.ReadString(json, "packaging_type_code"),
            LengthCm = reader.ReadDecimal(json, "length_cm"),
            WidthCm = reader.ReadDecimal(json, "width_cm"),
            HeightCm = reader.ReadDecimal(json, "height_cm"),
            Items = reader.ReadArray(json, "items").Select((item, index) => new ParcelItemInput(
                reader.ReadGuid(item, "sales_order_line_id", Path(index, "sales_order_line_id")),
                reader.ReadDecimal(item, "quantity", Path(index, "quantity")),
                reader.ReadGuid(item, "lot_id", Path(index, "lot_id")))),
        };
        return reader.EnsureTypesAsync(new UpdatePackingParcelCommand(parcelId, change), validator, cancellationToken);
    }

    private static string Path(int index, string field) => string.Create(CultureInfo.InvariantCulture, $"items.{index}.{field}");
}
