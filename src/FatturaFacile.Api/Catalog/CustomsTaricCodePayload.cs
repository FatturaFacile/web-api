// <copyright file="CustomsTaricCodePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Catalog;

/// <summary>
/// The fields of a customs tariff code request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class CustomsTaricCodePayload
{
    private readonly JsonFieldReader _reader;

    private CustomsTaricCodePayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public Optional<string?> Code { get; private init; }

    /// <summary>
    /// Gets the level.
    /// </summary>
    public Optional<string?> Level { get; private init; }

    /// <summary>
    /// Gets the chapter.
    /// </summary>
    public Optional<string?> Chapter { get; private init; }

    /// <summary>
    /// Gets the descriptions by locale.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Description { get; private init; }

    /// <summary>
    /// Gets the supplementary unit.
    /// </summary>
    public Optional<string?> SupplementaryUnit { get; private init; }

    /// <summary>
    /// Gets the notes on the duty rate.
    /// </summary>
    public Optional<string?> DutyRateNotes { get; private init; }

    /// <summary>
    /// Gets the activation flag.
    /// </summary>
    public Optional<bool?> IsActive { get; private init; }

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; private init; }

    /// <summary>
    /// Gets the last day of validity.
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; private init; }

    /// <summary>
    /// Gets the ad valorem duty rate.
    /// </summary>
    public Optional<decimal?> DutyRatePercent { get; private init; }

    /// <summary>
    /// Gets the specific duty amount.
    /// </summary>
    public Optional<decimal?> DutySpecificAmount { get; private init; }

    /// <summary>
    /// Gets the specific duty currency.
    /// </summary>
    public Optional<string?> DutySpecificCurrency { get; private init; }

    /// <summary>
    /// Gets the specific duty unit.
    /// </summary>
    public Optional<string?> DutySpecificUnit { get; private init; }

    /// <summary>
    /// Gets the measures.
    /// </summary>
    public Optional<IReadOnlyList<TaricMeasureInput>?> Measures { get; private init; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CustomsTaricCodePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new CustomsTaricCodePayload(reader)
        {
            Code = reader.ReadString(body, "code"),
            Level = reader.ReadString(body, "level"),
            Chapter = reader.ReadString(body, "chapter"),
            Description = reader.ReadStringMap(body, "description"),
            SupplementaryUnit = reader.ReadString(body, "supplementary_unit"),
            DutyRateNotes = reader.ReadString(body, "duty_rate_notes"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            DutyRatePercent = reader.ReadDecimal(body, "duty_rate_percent"),
            DutySpecificAmount = reader.ReadDecimal(body, "duty_specific_amount"),
            DutySpecificCurrency = reader.ReadString(body, "duty_specific_currency"),
            DutySpecificUnit = reader.ReadString(body, "duty_specific_unit"),
            Measures = reader.ReadArray(body, "measures").Select((item, index) => ReadMeasure(reader, item, index)),
        };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveCustomsTaricCodeCommand> EnsureTypesAsync(SaveCustomsTaricCodeCommand command, IValidator<SaveCustomsTaricCodeCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The code to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveCustomsTaricCodeCommand ToCommand(Guid? id) => new(id)
    {
        Code = Code,
        Level = Level,
        Chapter = Chapter,
        Description = Description,
        SupplementaryUnit = SupplementaryUnit,
        DutyRateNotes = DutyRateNotes,
        IsActive = IsActive,
        ValidFrom = ValidFrom,
        ValidTo = ValidTo,
        DutyRatePercent = DutyRatePercent,
        DutySpecificAmount = DutySpecificAmount,
        DutySpecificCurrency = DutySpecificCurrency,
        DutySpecificUnit = DutySpecificUnit,
        Measures = Measures,
    };

    private static TaricMeasureInput ReadMeasure(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "measures." + index.ToString(CultureInfo.InvariantCulture);
        return new TaricMeasureInput(
            reader.ReadString(item, "type", key + ".type").Value,
            reader.ReadString(item, "geographical_area", key + ".geographical_area").Value,
            reader.ReadDecimal(item, "rate_percent", key + ".rate_percent").Value,
            reader.ReadDateOnly(item, "valid_from", key + ".valid_from").Value,
            reader.ReadDateOnly(item, "valid_to", key + ".valid_to").Value,
            reader.ReadString(item, "legal_base", key + ".legal_base").Value);
    }
}
