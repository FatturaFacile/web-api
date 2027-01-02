// <copyright file="SurveyMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// A member of the company who can own a recovery case.
/// </summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
public sealed record SurveyMemberDto(Guid Id, string Name);
