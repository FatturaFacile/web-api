// <copyright file="ItalianVatSectionPayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianVat.Sections;
using FluentValidation;

namespace FatturaFacile.Api.ItalianVat;

/// <summary>
/// Reads the bodies of the sectional endpoints.
/// </summary>
public static class ItalianVatSectionPayloads
{
    /// <summary>
    /// Reads the body of a new sectional, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateItalianVatSectionCommand> ReadCreateAsync(JsonElement body, IValidator<CreateItalianVatSectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateItalianVatSectionCommand
        {
            RegisterType = reader.ReadString(body, "register_type").Value,
            Code = reader.ReadString(body, "code").Value?.ToUpperInvariant(),
            Name = reader.ReadString(body, "name").Value,
            DocumentKind = reader.ReadString(body, "document_kind").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of a sectional update.
    /// </summary>
    /// <param name="id">The sectional.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateItalianVatSectionCommand> ReadUpdateAsync(Guid id, JsonElement body, IValidator<UpdateItalianVatSectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateItalianVatSectionCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
