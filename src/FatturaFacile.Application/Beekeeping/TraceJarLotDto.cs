// <copyright file="TraceJarLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A jar lot in a trace.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="JarLotCode">The jar lot code.</param>
/// <param name="JarredOn">The jarring date.</param>
/// <param name="JarFormatG">The jar format in grams.</param>
/// <param name="JarsCount">The number of jars.</param>
/// <param name="BestBefore">The best-before date.</param>
/// <param name="OriginCountry">The country of origin.</param>
public sealed record TraceJarLotDto(
    Guid Id,
    string JarLotCode,
    DateOnly JarredOn,
    int JarFormatG,
    int JarsCount,
    DateOnly BestBefore,
    string OriginCountry);
