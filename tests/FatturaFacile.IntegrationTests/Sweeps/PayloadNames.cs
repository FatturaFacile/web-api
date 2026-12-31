// <copyright file="PayloadNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Behaviors;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>Finds the field names a request reader can ask for.</summary>
public static partial class PayloadNames
{
    private const byte LoadString = 0x72;
    private const byte UserStringTable = 0x70;
    private const string AccessibilityRule = "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields";

    [GeneratedRegex(@"^[a-z][a-z0-9_.\[\]]{0,60}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FieldName { get; }

    /// <summary>The literals in the code of the reader, plus the properties of what it builds.</summary>
    /// <param name="reader">The type that declares the reader.</param>
    /// <param name="built">The type the reader returns.</param>
    /// <returns>The names.</returns>
    [SuppressMessage("Major Code Smell", AccessibilityRule, Justification = "Only reads the string literals of the code.")]
    public static IReadOnlyList<string> Of(Type reader, Type built)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(built);
        var names = new SortedSet<string>(StringComparer.Ordinal);
        AddLiterals(reader, names);
        foreach (var nested in reader.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
        {
            AddLiterals(nested, names);
        }

        foreach (var property in built.GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            _ = names.Add(FieldNames.ToSnakeCase(property.Name));
        }

        return [.. names];
    }

    [SuppressMessage("Major Code Smell", AccessibilityRule, Justification = "Only reads the string literals of the code.")]
    private static void AddLiterals(Type type, SortedSet<string> names)
    {
        const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var method in type.GetMethods(Declared).Cast<MethodBase>().Concat(type.GetConstructors(Declared)))
        {
            var code = method.GetMethodBody()?.GetILAsByteArray() ?? [];
            for (var i = 0; i + 4 < code.Length; i++)
            {
                // "ldstr" is followed by a token of the user string table.
                if (code[i] == LoadString && code[i + 4] == UserStringTable)
                {
                    AddLiteral(type.Module, BitConverter.ToInt32(code, i + 1), names);
                }
            }
        }
    }

    private static void AddLiteral(Module module, int token, SortedSet<string> names)
    {
        try
        {
            var text = module.ResolveString(token);
            if (FieldName.IsMatch(text))
            {
                _ = names.Add(text);
            }
        }
        catch (ArgumentException)
        {
            // Bytes of another instruction that only looked like a string token.
        }
    }
}
