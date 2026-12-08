// <copyright file="GetSdiChannelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Reads the SDI channel of the current tenant. Owners and administrators only.
/// </summary>
public sealed record GetSdiChannelQuery : IRequest<SdiChannelDto>;
