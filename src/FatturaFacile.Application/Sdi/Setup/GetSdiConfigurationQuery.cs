// <copyright file="GetSdiConfigurationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Setup;

/// <summary>
/// Reads the SDI configuration of the current tenant; the defaults when none was saved.
/// </summary>
public sealed record GetSdiConfigurationQuery : IRequest<SdiConfigurationDto>;
