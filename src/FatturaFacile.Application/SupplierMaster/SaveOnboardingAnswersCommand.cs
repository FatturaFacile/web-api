// <copyright file="SaveOnboardingAnswersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Saves answers.</summary>
/// <param name="Id">The onboarding.</param>
/// <param name="Answers">The answers.</param>
public sealed record SaveOnboardingAnswersCommand(Guid Id, IReadOnlyList<AnswerInput>? Answers) : IRequest<OnboardingDto>;
