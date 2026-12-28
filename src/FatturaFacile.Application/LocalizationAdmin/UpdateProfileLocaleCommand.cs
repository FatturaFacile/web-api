// <copyright file="UpdateProfileLocaleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Changes the interface language of the signed-in user.</summary>
/// <param name="Locale">The locale code.</param>
public sealed record UpdateProfileLocaleCommand(string? Locale) : IRequest<ProfileLocaleDto>;
