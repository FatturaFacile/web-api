// <copyright file="ExecuteFiscalZClosureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Closes the fiscal day of a device.</summary>
public sealed record ExecuteFiscalZClosureCommand : IRequest<FiscalClosureDto>
{
    /// <summary>Gets the device, taken from the route.</summary>
    [JsonIgnore]
    public Guid DeviceId { get; init; }

    /// <summary>Gets the day to close; today in the calendar of the device when empty.</summary>
    [JsonPropertyName("closure_date")]
    public DateOnly? ClosureDate { get; init; }
}
