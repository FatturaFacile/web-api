// <copyright file="GetAcademyProgressQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// The progress of the caller.
/// </summary>
/// <param name="Locale">The requested locale.</param>
public sealed record GetAcademyProgressQuery(string? Locale) : IQuery<AcademyProgressDto>, IAcademyLocaleRequest;
