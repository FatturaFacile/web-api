// <copyright file="ResourceErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>The failures of resource planning.</summary>
public static class ResourceErrors
{
    /// <summary>The person is not a member of the company.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException UnknownPerson() => new("prj_capacity_unknown_user", "user_id", "The person is not a member of the company.");
}
