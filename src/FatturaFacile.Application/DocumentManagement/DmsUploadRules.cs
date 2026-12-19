// <copyright file="DmsUploadRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The validation rules of the files sent to the document manager.</summary>
public static class DmsUploadRules
{
    /// <summary>Checks a file.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="file">The file.</param>
    /// <param name="required">True when the file must be sent.</param>
    /// <param name="allowed">The accepted extensions.</param>
    /// <param name="maxKilobytes">The largest accepted size.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(DmsUpload? file, bool required, IReadOnlyList<string> allowed, int maxKilobytes, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(allowed);
        ArgumentNullException.ThrowIfNull(context);
        if (file is null)
        {
            if (required)
            {
                context.AddFailure("file", "The file field is required.");
            }

            return;
        }

        if (file.Content.Length > maxKilobytes * 1024L)
        {
            context.AddFailure("file", string.Create(CultureInfo.InvariantCulture, $"The file field must not be greater than {maxKilobytes} kilobytes."));
        }
        else if (DmsFileRules.ContentTypeOf(file, allowed) is null)
        {
            context.AddFailure("file", $"The file field must be a file of type: {string.Join(", ", allowed)}.");
        }
    }

    /// <summary>Checks an optional text.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="value">The text.</param>
    /// <param name="field">The name of the field.</param>
    /// <param name="limit">The longest accepted text.</param>
    /// <param name="context">The validation context.</param>
    public static void MaxLength<T>(string? value, string field, int limit, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(context);
        if (value is not null && value.Length > limit)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {limit} characters."));
        }
    }
}
