// <copyright file="DunningStepInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>A step of a dunning strategy as sent; a field that was left out is <see langword="null"/>.</summary>
/// <param name="Name">The name.</param>
/// <param name="DaysAfterDue">The days after the due date the step becomes due.</param>
/// <param name="Channel">The channel.</param>
/// <param name="TemplateKey">The key of the message template.</param>
/// <param name="FeeAmount">The fee charged at the step.</param>
/// <param name="Escalates">Whether the step escalates the case.</param>
public sealed record DunningStepInput(string? Name, int? DaysAfterDue, string? Channel, string? TemplateKey, decimal? FeeAmount, bool? Escalates);
