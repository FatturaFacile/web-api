// <copyright file="UpdateStatutoryNotesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="UpdateStatutoryNotesCommand"/>.</summary>
public sealed class UpdateStatutoryNotesCommandValidator : AbstractValidator<UpdateStatutoryNotesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateStatutoryNotesCommandValidator"/> class.</summary>
    public UpdateStatutoryNotesCommandValidator()
    {
        _ = RuleFor(c => c.Tables)
            .Must(t => t is null || TablesAreObjects(t.Value))
            .OverridePropertyName("tables")
            .WithMessage("The tables field must be an object of tables.");
        _ = RuleFor(c => c.Sections)
            .Must(s => s is null || (s.Count <= 60 && s.All(Valid)))
            .OverridePropertyName("sections")
            .WithMessage("The sections field is invalid: at most 60 sections, each with a key (100), an optional title (200) and a body (20000).");
    }

    private static bool TablesAreObjects(JsonElement tables) =>
        tables.ValueKind == JsonValueKind.Object
        && tables.Deserialize<Dictionary<string, JsonElement>>()!.Values.All(v => v.ValueKind == JsonValueKind.Object);

    private static bool Valid(JsonElement section) =>
        section.ValueKind == JsonValueKind.Object
        && Text(section, "key") is { Length: > 0 and <= 100 }
        && ValidContent(section);

    private static bool ValidContent(JsonElement section) => Text(section, "body") is { Length: > 0 and <= 20000 } && ValidTitle(section);

    private static bool ValidTitle(JsonElement section) =>
        !section.TryGetProperty("title", out var title)
        || title.ValueKind == JsonValueKind.Null
        || (title.ValueKind == JsonValueKind.String && title.GetString()!.Length <= 200);

    private static string? Text(JsonElement section, string name) =>
        section.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
