// <copyright file="SalesOrderShipmentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Orders;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a "create-ddt" request body: the delivery note fields of <see cref="SalesOrderDeliveryNotePayload"/> and
/// the "residual_mode" of Laravel "CreateDdtRequest", one of <see cref="ShipmentResidualModes.All"/>. The residual mode is
/// validated and accepted; every mode leaves the residual open (see <see cref="ShipmentResidualModes"/>).
/// </summary>
public sealed class SalesOrderShipmentPayload
{
    private const string ResidualField = "residual_mode";

    private readonly SalesOrderDeliveryNotePayload _shipment;
    private readonly JsonFieldReader _reader;
    private readonly string? _residualMode;

    private SalesOrderShipmentPayload(SalesOrderDeliveryNotePayload shipment, JsonFieldReader reader, string? residualMode)
    {
        _shipment = shipment;
        _reader = reader;
        _residualMode = residualMode;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body; an absent body reads as an empty one.</param>
    /// <returns>The payload; errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesOrderShipmentPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var residual = reader.ReadString(body, ResidualField).Value;
        return new SalesOrderShipmentPayload(SalesOrderDeliveryNotePayload.Parse(body), reader, residual);
    }

    /// <summary>
    /// Builds the shipping command and fails with every field error at once, the residual mode included.
    /// </summary>
    /// <param name="id">The order to ship.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">The body has invalid fields.</exception>
    public async Task<ConvertSalesOrderToDeliveryNoteCommand> EnsureTypesAsync(Guid id, IValidator<ConvertSalesOrderToDeliveryNoteCommand> validator, CancellationToken cancellationToken)
    {
        var residualErrors = new Dictionary<string, IReadOnlyList<string>>(_reader.TypeErrors, StringComparer.Ordinal);
        if (_residualMode is not null && !ShipmentResidualModes.All.Contains(_residualMode, StringComparer.Ordinal))
        {
            residualErrors[ResidualField] = ["The selected residual mode is invalid."];
        }

        ConvertSalesOrderToDeliveryNoteCommand command;
        try
        {
            command = await _shipment.EnsureTypesAsync(_shipment.ToCommand(id), validator, cancellationToken).ConfigureAwait(false);
        }
        catch (RequestValidationException ex) when (residualErrors.Count > 0)
        {
            var merged = new Dictionary<string, IReadOnlyList<string>>(ex.Errors, StringComparer.Ordinal);
            foreach (var (field, messages) in residualErrors)
            {
                merged[field] = messages;
            }

            throw new RequestValidationException(merged);
        }

        return residualErrors.Count == 0 ? command : throw new RequestValidationException(residualErrors);
    }
}
