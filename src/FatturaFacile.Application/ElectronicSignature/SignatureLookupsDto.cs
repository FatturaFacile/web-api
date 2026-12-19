// <copyright file="SignatureLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What the forms of the signature center need: the allowed values, the providers and the templates in use.</summary>
public sealed class SignatureLookupsDto
{
    /// <summary>Gets the tiers.</summary>
    public IReadOnlyList<string> Levels { get; init; } = [];

    /// <summary>Gets the legal frameworks.</summary>
    public IReadOnlyList<string> Jurisdictions { get; init; } = [];

    /// <summary>Gets the routings.</summary>
    public IReadOnlyList<string> RoutingModes { get; init; } = [];

    /// <summary>Gets the identity checks.</summary>
    public IReadOnlyList<string> AuthMethods { get; init; } = [];

    /// <summary>Gets the roles of a recipient.</summary>
    public IReadOnlyList<string> Roles { get; init; } = [];

    /// <summary>Gets the kinds of document.</summary>
    public IReadOnlyList<string> SignableTypes { get; init; } = [];

    /// <summary>Gets the capabilities of every provider.</summary>
    public IReadOnlyList<SignatureProviderCapabilityDto> Capabilities { get; init; } = [];

    /// <summary>Gets the provider configurations that are active.</summary>
    public IReadOnlyList<SignatureProviderConfigDto> Providers { get; init; } = [];

    /// <summary>Gets the templates that are active.</summary>
    public IReadOnlyList<SignatureTemplateDto> Templates { get; init; } = [];
}
