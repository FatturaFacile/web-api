// <copyright file="AcceptAllValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A validator without rules: only the type errors of a payload remain.</summary>
/// <typeparam name="T">The command type.</typeparam>
internal sealed class AcceptAllValidator<T> : AbstractValidator<T>;
