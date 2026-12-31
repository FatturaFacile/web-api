// <copyright file="DangerousGoodsChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The field checks shared by the validators of the module.</summary>
/// <typeparam name="T">The command type.</typeparam>
/// <param name="context">The validation context.</param>
/// <param name="creating">Whether a record is being created.</param>
internal sealed class DangerousGoodsChecks<T>(ValidationContext<T> context, bool creating)
{
    /// <summary>Requires a field at creation.</summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    public void Present<TValue>(string field, Optional<TValue> value)
    {
        if (value.HasValue ? value.Value is null : creating)
        {
            Fail(field, "field is required.");
        }
    }

    /// <summary>Checks a text.</summary>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="max">The maximum length.</param>
    /// <param name="required">Whether the field is required at creation and cannot be cleared.</param>
    /// <param name="valid">An extra rule.</param>
    public void Text(string field, Optional<string?> value, int max, bool required = false, Func<string, bool>? valid = null)
    {
        if (required && (value.HasValue ? string.IsNullOrWhiteSpace(value.Value) : creating))
        {
            Fail(field, "field is required.");
        }
        else if (value.Value is { } text && (text.Length > max || valid?.Invoke(text) == false))
        {
            Fail(field, "field is invalid.");
        }
    }

    /// <summary>Checks a list.</summary>
    /// <param name="field">The field.</param>
    /// <param name="values">The values.</param>
    /// <param name="max">The maximum count.</param>
    /// <param name="valid">The rule of an element.</param>
    public void List(string field, IReadOnlyList<string>? values, int max, Func<string, bool> valid)
    {
        if (values is not null && (values.Count > max || !values.All(valid)))
        {
            Fail(field, "field is invalid.");
        }
    }

    /// <summary>Checks a range.</summary>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The minimum.</param>
    /// <param name="max">The maximum.</param>
    public void Number(string field, decimal? value, decimal min, decimal max)
    {
        if (value < min || value > max)
        {
            Fail(field, "field is out of range.");
        }
    }

    private void Fail(string field, string message) =>
        context.AddFailure(field, "The " + field.Replace('_', ' ') + " " + message);
}
