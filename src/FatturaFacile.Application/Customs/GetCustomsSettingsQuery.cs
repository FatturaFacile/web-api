// <copyright file="GetCustomsSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Reads the customs settings of the company, with the defaults while nothing was saved.</summary>
public sealed record GetCustomsSettingsQuery : IRequest<CustomsSettingsDto>;
