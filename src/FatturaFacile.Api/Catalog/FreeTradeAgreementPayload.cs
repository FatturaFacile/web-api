// <copyright file="FreeTradeAgreementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Catalog.TradeAgreements;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Catalog;

/// <summary>
/// The fields of a free trade agreement request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class FreeTradeAgreementPayload
{
    private readonly JsonFieldReader _reader;

    private FreeTradeAgreementPayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public Optional<string?> Code { get; private init; }

    /// <summary>
    /// Gets the names by locale.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Name { get; private init; }

    /// <summary>
    /// Gets the partner countries.
    /// </summary>
    public Optional<IReadOnlyList<string>?> PartnerCountries { get; private init; }

    /// <summary>
    /// Gets the value threshold in euro.
    /// </summary>
    public Optional<decimal?> ValueThresholdEur { get; private init; }

    /// <summary>
    /// Gets the value threshold in Swiss francs.
    /// </summary>
    public Optional<decimal?> ValueThresholdChf { get; private init; }

    /// <summary>
    /// Gets the proofs of origin.
    /// </summary>
    public Optional<IReadOnlyList<string>?> ProofTypes { get; private init; }

    /// <summary>
    /// Gets the approved exporter support flag.
    /// </summary>
    public Optional<bool?> SupportsApprovedExporter { get; private init; }

    /// <summary>
    /// Gets the REX support flag.
    /// </summary>
    public Optional<bool?> SupportsRex { get; private init; }

    /// <summary>
    /// Gets the declaration texts with an authorization.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> DeclarationTemplates { get; private init; }

    /// <summary>
    /// Gets the declaration texts without an authorization.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> DeclarationTemplatesNoAuth { get; private init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; private init; }

    /// <summary>
    /// Gets the activation flag.
    /// </summary>
    public Optional<bool?> IsActive { get; private init; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static FreeTradeAgreementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new FreeTradeAgreementPayload(reader)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadStringMap(body, "name"),
            PartnerCountries = reader.ReadStringList(body, "partner_countries"),
            ValueThresholdEur = reader.ReadDecimal(body, "value_threshold_eur"),
            ValueThresholdChf = reader.ReadDecimal(body, "value_threshold_chf"),
            ProofTypes = reader.ReadStringList(body, "proof_types"),
            SupportsApprovedExporter = reader.ReadBoolean(body, "supports_approved_exporter"),
            SupportsRex = reader.ReadBoolean(body, "supports_rex"),
            DeclarationTemplates = reader.ReadStringMap(body, "declaration_templates"),
            DeclarationTemplatesNoAuth = reader.ReadStringMap(body, "declaration_templates_no_auth"),
            Notes = reader.ReadString(body, "notes"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveFreeTradeAgreementCommand> EnsureTypesAsync(SaveFreeTradeAgreementCommand command, IValidator<SaveFreeTradeAgreementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The agreement to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveFreeTradeAgreementCommand ToCommand(Guid? id) => new(id)
    {
        Code = Code,
        Name = Name,
        PartnerCountries = PartnerCountries,
        ValueThresholdEur = ValueThresholdEur,
        ValueThresholdChf = ValueThresholdChf,
        ProofTypes = ProofTypes,
        SupportsApprovedExporter = SupportsApprovedExporter,
        SupportsRex = SupportsRex,
        DeclarationTemplates = DeclarationTemplates,
        DeclarationTemplatesNoAuth = DeclarationTemplatesNoAuth,
        Notes = Notes,
        IsActive = IsActive,
    };
}
