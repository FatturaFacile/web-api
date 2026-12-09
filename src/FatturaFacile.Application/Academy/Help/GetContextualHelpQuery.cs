// <copyright file="GetContextualHelpQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Help;

/// <summary>
/// The help article of an ERP route.
/// </summary>
/// <param name="Route">The route.</param>
/// <param name="Locale">The requested locale.</param>
public sealed record GetContextualHelpQuery(string? Route, string? Locale) : IQuery<ContextualHelpDto>, IAcademyLocaleRequest;
