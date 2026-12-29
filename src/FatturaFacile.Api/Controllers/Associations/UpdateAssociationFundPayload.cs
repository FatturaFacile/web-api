// <copyright file="UpdateAssociationFundPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The changes of a fund. A setter runs only for a property that was sent, so an explicit null clears a field.</summary>
public sealed class UpdateAssociationFundPayload
{
    /// <summary>Gets or sets the code.</summary>
    [JsonPropertyName("code")]
    public string? Code
    {
        get => CodeChange.Value;
        set => CodeChange = new(value);
    }

    /// <summary>Gets or sets the name.</summary>
    [JsonPropertyName("name")]
    public string? Name
    {
        get => NameChange.Value;
        set => NameChange = new(value);
    }

    /// <summary>Gets or sets the kind.</summary>
    [JsonPropertyName("fund_type")]
    public string? FundType
    {
        get => FundTypeChange.Value;
        set => FundTypeChange = new(value);
    }

    /// <summary>Gets or sets the description.</summary>
    [JsonPropertyName("description")]
    public string? Description
    {
        get => DescriptionChange.Value;
        set => DescriptionChange = new(value);
    }

    /// <summary>Gets or sets the target.</summary>
    [JsonPropertyName("target_amount")]
    public decimal? TargetAmount
    {
        get => TargetAmountChange.Value;
        set => TargetAmountChange = new(value);
    }

    /// <summary>Gets or sets the first day.</summary>
    [JsonPropertyName("starts_on")]
    public DateOnly? StartsOn
    {
        get => StartsOnChange.Value;
        set => StartsOnChange = new(value);
    }

    /// <summary>Gets or sets the last day.</summary>
    [JsonPropertyName("ends_on")]
    public DateOnly? EndsOn
    {
        get => EndsOnChange.Value;
        set => EndsOnChange = new(value);
    }

    /// <summary>Gets or sets whether the fund is in use.</summary>
    [JsonPropertyName("is_active")]
    public bool? IsActive { get; set; }

    /// <summary>Gets the change of the code, absent when it was not sent.</summary>
    internal Optional<string?> CodeChange { get; private set; }

    /// <summary>Gets the change of the name, absent when it was not sent.</summary>
    internal Optional<string?> NameChange { get; private set; }

    /// <summary>Gets the change of the fund type, absent when it was not sent.</summary>
    internal Optional<string?> FundTypeChange { get; private set; }

    /// <summary>Gets the change of the description, absent when it was not sent.</summary>
    internal Optional<string?> DescriptionChange { get; private set; }

    /// <summary>Gets the change of the target amount, absent when it was not sent.</summary>
    internal Optional<decimal?> TargetAmountChange { get; private set; }

    /// <summary>Gets the change of the starts on, absent when it was not sent.</summary>
    internal Optional<DateOnly?> StartsOnChange { get; private set; }

    /// <summary>Gets the change of the ends on, absent when it was not sent.</summary>
    internal Optional<DateOnly?> EndsOnChange { get; private set; }
}
