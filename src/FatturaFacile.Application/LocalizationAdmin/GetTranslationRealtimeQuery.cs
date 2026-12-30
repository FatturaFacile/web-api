// <copyright file="GetTranslationRealtimeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The live translation channel of the company.</summary>
public sealed record GetTranslationRealtimeQuery : IRequest<TranslationRealtimeDto>;
