// <copyright file="DefaultRopaCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// The default processing activities and retention rules a tenant can seed (Laravel "default_ropa_templates.json"), read
/// from the embedded catalogue.
/// </summary>
public sealed class DefaultRopaCatalogue
{
    /// <summary>
    /// The name of the embedded catalogue resource.
    /// </summary>
    public const string ResourceName = "FatturaFacile.Application.Privacy.Governance.default-ropa-templates.json";

    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    private readonly Lazy<RopaCatalogueDocument> _document = new(Load);

    /// <summary>
    /// Gets the catalogue.
    /// </summary>
    public RopaCatalogueDocument Document => _document.Value;

    private static RopaCatalogueDocument Load()
    {
        using var stream = typeof(DefaultRopaCatalogue).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("The RoPA template catalogue is missing.");
        return JsonSerializer.Deserialize<RopaCatalogueDocument>(stream, Options)
            ?? throw new InvalidOperationException("The RoPA template catalogue is not valid JSON.");
    }
}
