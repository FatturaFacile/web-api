// <copyright file="ListPresetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The mailbox presets of the setup wizard.
/// </summary>
public sealed record ListPresetsQuery : IRequest<IReadOnlyList<PresetDto>>;
