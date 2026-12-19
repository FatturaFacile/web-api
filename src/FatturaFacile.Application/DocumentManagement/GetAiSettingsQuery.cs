// <copyright file="GetAiSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Shows whether the company enabled external AI providers (owners and administrators).</summary>
public sealed record GetAiSettingsQuery : IRequest<DmsAiSettingsDto>;
