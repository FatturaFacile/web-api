// <copyright file="ProductBrandPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Catalog;

/// <summary>
/// The fields of a brand request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class ProductBrandPayload
{
    private readonly JsonFieldReader _reader;

    private ProductBrandPayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public Optional<string?> Name { get; private init; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ProductBrandPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new ProductBrandPayload(reader) { Name = reader.ReadString(body, "name") };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveProductBrandCommand> EnsureTypesAsync(SaveProductBrandCommand command, IValidator<SaveProductBrandCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The brand to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveProductBrandCommand ToCommand(Guid? id) => new(id) { Name = Name };
}
