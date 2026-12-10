// <copyright file="GetOptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Options;

/// <summary>
/// Reads the values of the enumerations of the AI governance screens (Laravel "PlaygroundController@options").
/// </summary>
public sealed record GetOptionsQuery : IQuery<OptionsDto>;
