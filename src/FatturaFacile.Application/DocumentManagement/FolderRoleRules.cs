// <copyright file="FolderRoleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The validation rules the folder commands share.</summary>
public static class FolderRoleRules
{
    /// <summary>Checks the name of a folder.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="name">The name.</param>
    /// <param name="context">The validation context.</param>
    public static void CheckName<T>(string? name, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (string.IsNullOrWhiteSpace(name))
        {
            context.AddFailure("name", "The name field is required.");
        }

        DmsUploadRules.MaxLength(name, "name", 190, context);
    }

    /// <summary>Checks a list of roles.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="roles">The roles.</param>
    /// <param name="context">The validation context.</param>
    public static void CheckRoles<T>(IReadOnlyList<string>? roles, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (roles is null)
        {
            return;
        }

        for (var index = 0; index < roles.Count; index++)
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"access_roles.{index}");
            if (string.IsNullOrWhiteSpace(roles[index]))
            {
                context.AddFailure(field, "The access roles field must be a string.");
            }
            else
            {
                DmsUploadRules.MaxLength(roles[index], field, 60, context);
            }
        }
    }
}
