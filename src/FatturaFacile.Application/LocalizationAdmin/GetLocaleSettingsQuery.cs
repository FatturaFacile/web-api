// <copyright file="GetLocaleSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Reads the localization settings of the company.</summary>
public sealed record GetLocaleSettingsQuery : IRequest<LocaleSettingsDto>;
