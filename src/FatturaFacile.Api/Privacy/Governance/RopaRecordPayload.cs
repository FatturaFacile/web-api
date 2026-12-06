// <copyright file="RopaRecordPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using FluentValidation;

namespace FatturaFacile.Api.Privacy.Governance;

/// <summary>
/// The fields of a processing activity request body.
/// </summary>
public sealed class RopaRecordPayload
{
    private const string TransfersField = "cross_border_transfers";

    private readonly JsonFieldReader _reader;

    private RopaRecordPayload(JsonFieldReader reader, SaveRopaRecordCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command built from the body.
    /// </summary>
    public SaveRopaRecordCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="id">The activity to update, or <see langword="null"/> to create one.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static RopaRecordPayload Parse(JsonElement body, Guid? id = null)
    {
        var reader = new JsonFieldReader();
        var command = new SaveRopaRecordCommand
        {
            Id = id,
            ActivityCode = reader.ReadString(body, "activity_code"),
            ActivityName = reader.ReadString(body, "activity_name"),
            Purpose = reader.ReadString(body, "purpose"),
            LegalBasis = reader.ReadString(body, "legal_basis"),
            DataSubjectCategories = reader.ReadStringList(body, "data_subject_categories"),
            PersonalDataCategories = reader.ReadStringList(body, "personal_data_categories"),
            RecipientCategories = reader.ReadStringList(body, "recipient_categories"),
            CrossBorderTransfers = ReadTransfers(reader, body),
            TechnicalOrganizationalMeasures = reader.ReadStringList(body, "technical_organizational_measures"),
            RetentionPeriodMonths = reader.ReadInt(body, "retention_period_months"),
            RetentionLegalReference = reader.ReadString(body, "retention_legal_reference"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return new RopaRecordPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveRopaRecordCommand> EnsureTypesAsync(IValidator<SaveRopaRecordCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);

    private static Optional<IReadOnlyList<RopaCrossBorderTransferInput>?> ReadTransfers(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, TransfersField);
        if (!array.HasValue)
        {
            return default;
        }

        if (array.Value is null)
        {
            return new Optional<IReadOnlyList<RopaCrossBorderTransferInput>?>(value: null);
        }

        var items = new List<RopaCrossBorderTransferInput>(array.Value.Count);
        for (var index = 0; index < array.Value.Count; index++)
        {
            var prefix = TransfersField + "." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".";
            var item = array.Value[index];
            items.Add(new RopaCrossBorderTransferInput(
                reader.ReadString(item, "country_code", prefix + "country_code").Value,
                reader.ReadBoolean(item, "adequacy_decision", prefix + "adequacy_decision").Value,
                reader.ReadString(item, "safeguard_mechanism", prefix + "safeguard_mechanism").Value));
        }

        return new Optional<IReadOnlyList<RopaCrossBorderTransferInput>?>(items);
    }
}
