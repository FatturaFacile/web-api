// <copyright file="OaiReceiptRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Checks of the receipt payloads: amounts are numbers on a receipt and decimal strings on an e-receipt.</summary>
/// <param name="fail">The failure sink: path and message.</param>
public sealed partial class OaiReceiptRules(Action<string, string> fail)
{
    [GeneratedRegex(@"\A[0-9]+(\.[0-9]{1,2})?\z", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex MoneyPattern { get; }

    [GeneratedRegex(@"\A[0-9]+(\.[0-9]{1,3})?\z", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex QuantityPattern { get; }

    /// <summary>Checks an optional number.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <param name="minimum">The smallest value.</param>
    /// <param name="required">Whether it must be present.</param>
    public void Numeric(JsonObject source, string name, string path, decimal? minimum = 0m, bool required = false)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is null)
        {
            Missing(path, required);
        }
        else if (!decimal.TryParse(OaiText.Read(source, name), NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            fail(path, $"The {path} field must be a number.");
        }
        else if (value < minimum)
        {
            fail(path, $"The {path} field must be at least {minimum.Value.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Checks a quantity greater than zero.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    public void Positive(JsonObject source, string name, string path)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is null)
        {
            Missing(path, required: true);
        }
        else if (!decimal.TryParse(OaiText.Read(source, name), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || value <= 0m)
        {
            fail(path, $"The {path} field must be greater than 0.");
        }
    }

    /// <summary>Checks an amount written with at most two decimals.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    /// <param name="required">Whether it must be present.</param>
    public void Money(JsonObject source, string name, string path, bool required = false) => Matches(source, name, path, MoneyPattern, required);

    /// <summary>Checks a quantity written with at most three decimals.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    public void Quantity(JsonObject source, string name, string path) => Matches(source, name, path, QuantityPattern, required: true);

    /// <summary>Requires a JSON boolean when the member is present.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="path">The dotted path.</param>
    public void Flag(JsonObject source, string name, string path)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is { } node && node.GetValueKind() is not (JsonValueKind.True or JsonValueKind.False))
        {
            fail(path, $"The {path} field must be true or false.");
        }
    }

    /// <summary>Checks an optional text of an exact length.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The member.</param>
    /// <param name="length">The length.</param>
    public void Exactly(JsonObject source, string name, int length)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is not null && OaiText.Read(source, name)?.Length != length)
        {
            fail(name, $"The {name} field must be {length.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private void Matches(JsonObject source, string name, string path, Regex pattern, bool required)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source[name] is null)
        {
            Missing(path, required);
        }
        else if (!pattern.IsMatch(OaiText.Read(source, name) ?? string.Empty))
        {
            fail(path, $"The {path} field format is invalid.");
        }
    }

    private void Missing(string path, bool required)
    {
        if (required)
        {
            fail(path, $"The {path} field is required.");
        }
    }
}
