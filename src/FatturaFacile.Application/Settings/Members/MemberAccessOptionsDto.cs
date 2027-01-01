// <copyright file="MemberAccessOptionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// The choices of the member form.
/// </summary>
/// <param name="Roles">The assignable roles.</param>
/// <param name="Modules">The modules whose access can be configured per member.</param>
/// <param name="Levels">The access levels.</param>
public sealed record MemberAccessOptionsDto(IReadOnlyList<string> Roles, IReadOnlyList<string> Modules, IReadOnlyList<string> Levels);
