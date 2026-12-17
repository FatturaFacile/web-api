// <copyright file="MilestoneInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>A milestone sent when a project is opened.</summary>
/// <param name="Name">The name.</param>
/// <param name="MilestoneDate">The date.</param>
/// <param name="BillingAmount">The billing amount.</param>
/// <param name="BillingPercentage">The billing percentage.</param>
public sealed record MilestoneInput(string? Name, DateOnly? MilestoneDate, decimal? BillingAmount, decimal? BillingPercentage);
