// <copyright file="SaveLetterheadProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Creates a letterhead profile or, with an identifier, changes one: a field that the request does not send keeps its value. The first profile of a
/// company becomes its default.
/// </summary>
/// <param name="Id">The profile to change, or <see langword="null"/> to create one.</param>
/// <param name="BrandName">The brand name.</param>
/// <param name="LogoAssetPath">The path of the logo.</param>
/// <param name="SecondaryLogoPath">The path of the secondary logo.</param>
/// <param name="HeaderHtml">The header.</param>
/// <param name="FooterHtml">The footer.</param>
/// <param name="PrimaryColorHex">The primary colour.</param>
/// <param name="AccentColorHex">The accent colour.</param>
/// <param name="IbanChf">The IBAN of the account in Swiss francs, without spaces and in capitals.</param>
/// <param name="IbanEur">The IBAN of the account in euro, without spaces and in capitals.</param>
/// <param name="QrIban">The QR-IBAN, without spaces and in capitals.</param>
/// <param name="IsDefault">Whether the profile becomes the default.</param>
public sealed record SaveLetterheadProfileCommand(
    Guid? Id,
    string? BrandName,
    Optional<string?> LogoAssetPath,
    Optional<string?> SecondaryLogoPath,
    Optional<JsonElement?> HeaderHtml,
    Optional<JsonElement?> FooterHtml,
    Optional<string?> PrimaryColorHex,
    Optional<string?> AccentColorHex,
    Optional<string?> IbanChf,
    Optional<string?> IbanEur,
    Optional<string?> QrIban,
    Optional<bool?> IsDefault) : ICommand<PrintLetterheadProfileDto>, ITransactionalRequest;
