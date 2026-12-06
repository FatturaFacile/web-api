// <copyright file="ContractCallOffPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a call-off request: order_date, expected_delivery_date, cost_center_id, project_id, notes and the lines
/// (supplier_contract_line_id, quantity_ordered, expected_delivery_date).
/// </summary>
public sealed class ContractCallOffPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ContractCallOffInput _input;

    private ContractCallOffPayload(JsonFieldReader reader, ContractCallOffInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ContractCallOffPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new ContractCallOffInput
        {
            OrderDate = reader.ReadDateOnly(body, "order_date"),
            ExpectedDeliveryDate = reader.ReadDateOnly(body, "expected_delivery_date"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            Notes = reader.ReadString(body, "notes"),
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index)),
        };
        return new ContractCallOffPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="contractId">The agreement of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateContractCallOffCommand> EnsureAsync(Guid contractId, IValidator<CreateContractCallOffCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateContractCallOffCommand(contractId, _input), validator, cancellationToken);

    private static ContractCallOffLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
        return new ContractCallOffLineInput(
            reader.ReadGuid(line, "supplier_contract_line_id", key + ".supplier_contract_line_id").Value,
            reader.ReadDecimal(line, "quantity_ordered", key + ".quantity_ordered").Value,
            reader.ReadDateOnly(line, "expected_delivery_date", key + ".expected_delivery_date").Value);
    }
}
