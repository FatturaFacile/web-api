// <copyright file="SalesTeamPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Commissions;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The body of "POST sales-teams": the name and the representatives to put in the team.
/// </summary>
public sealed class SalesTeamPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateSalesTeamCommand _command;

    private SalesTeamPayload(JsonFieldReader reader, CreateSalesTeamCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesTeamPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSalesTeamCommand
        {
            Name = reader.ReadString(body, "name"),
            SalesRepresentativeIds = reader.ReadStringList(body, "sales_representative_ids"),
        };
        return new SalesTeamPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSalesTeamCommand> EnsureTypesAsync(IValidator<CreateSalesTeamCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
