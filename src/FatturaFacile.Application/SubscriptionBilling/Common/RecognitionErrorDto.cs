// <copyright file="RecognitionErrorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A month that could not be recognized.
/// </summary>
/// <param name="Month">The month, as its last day.</param>
/// <param name="Error">What went wrong, cut to 500 characters.</param>
public sealed record RecognitionErrorDto(DateOnly Month, string Error);
