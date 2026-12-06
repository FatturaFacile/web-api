// <copyright file="DocumentTemplatePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Settings.DocumentTemplates;
using FluentValidation;

namespace FatturaFacile.Api.Settings;

/// <summary>
/// The fields of a document template request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class DocumentTemplatePayload
{
    private readonly JsonFieldReader _reader;

    private DocumentTemplatePayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the base64 logo.
    /// </summary>
    public Optional<string?> LogoBase64 { get; private init; }

    /// <summary>
    /// Gets the primary colour.
    /// </summary>
    public Optional<string?> PrimaryColor { get; private init; }

    /// <summary>
    /// Gets the secondary colour.
    /// </summary>
    public Optional<string?> SecondaryColor { get; private init; }

    /// <summary>
    /// Gets the footer text.
    /// </summary>
    public Optional<string?> FooterText { get; private init; }

    /// <summary>
    /// Gets the JSON type errors, keyed by field.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> TypeErrors => _reader.TypeErrors;

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are collected in <see cref="TypeErrors"/>.</returns>
    public static DocumentTemplatePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new DocumentTemplatePayload(reader)
        {
            LogoBase64 = reader.ReadString(body, "logo_base64"),
            PrimaryColor = reader.ReadString(body, "primary_color"),
            SecondaryColor = reader.ReadString(body, "secondary_color"),
            FooterText = reader.ReadString(body, "footer_text"),
        };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypes{T}"/>.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">The payload has type errors.</exception>
    public T EnsureTypes<T>(T command, IValidator<T> validator) => _reader.EnsureTypes(command, validator);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="documentType">The document type of the route.</param>
    /// <returns>The command.</returns>
    public SaveDocumentTemplateCommand ToCommand(string documentType) => new(documentType)
    {
        LogoBase64 = LogoBase64,
        PrimaryColor = PrimaryColor,
        SecondaryColor = SecondaryColor,
        FooterText = FooterText,
    };
}
