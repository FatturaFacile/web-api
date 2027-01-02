// <copyright file="SurveyPublicLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The invitation behind a token, with its rule.
/// </summary>
/// <param name="Dispatch">The invitation.</param>
/// <param name="Template">Its rule.</param>
public sealed record SurveyPublicLink(SurveyDispatch Dispatch, SurveyTemplate Template);
