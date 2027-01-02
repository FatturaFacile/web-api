// <copyright file="SurveyInvitation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The message of an invitation.
/// </summary>
/// <param name="Subject">The subject of an email.</param>
/// <param name="Body">The body.</param>
public sealed record SurveyInvitation(string Subject, string Body);
