// <copyright file="ConnectionTestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// The result of testing the credentials of a channel against its shop.
/// </summary>
/// <param name="Connected">Whether the shop accepted the credentials.</param>
/// <param name="Driver">The platform.</param>
public sealed record ConnectionTestDto(bool Connected, string Driver);
