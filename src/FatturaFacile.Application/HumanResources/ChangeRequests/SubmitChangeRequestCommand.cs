// <copyright file="SubmitChangeRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Asks for a change to the own record.</summary>
public sealed record SubmitChangeRequestCommand : ICommand<ProfileChangeRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the group of fields.</summary>
    public Optional<string?> FieldGroup { get; init; }

    /// <summary>Gets the proposed values.</summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> ProposedPayload { get; init; }
}
