// <copyright file="FieldMerge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.MasterData;

/// <summary>Chooses the value of every field: the named partner, else the survivor, else the first absorbed that has one.</summary>
public static class FieldMerge
{
    /// <summary>Plans the values of the survivor and the outcome per absorbed partner.</summary>
    /// <param name="survivor">The kept partner.</param>
    /// <param name="absorbed">The partners to archive.</param>
    /// <param name="choices">Field to partner.</param>
    /// <returns>The values and, per absorbed partner, the outcome of its differing fields.</returns>
    public static (Dictionary<string, string?> Values, Dictionary<Guid, Dictionary<string, FieldResolutionDto>> Outcomes) Plan(
        Contact survivor,
        IReadOnlyList<Contact> absorbed,
        IReadOnlyDictionary<string, Guid> choices)
    {
        ArgumentNullException.ThrowIfNull(survivor);
        ArgumentNullException.ThrowIfNull(absorbed);
        ArgumentNullException.ThrowIfNull(choices);
        var own = PartnerFields.Read(survivor);
        var others = absorbed.Select(a => (a.Id, Fields: PartnerFields.Read(a))).ToList();
        var values = new Dictionary<string, string?>(own, StringComparer.Ordinal);
        var outcomes = others.ToDictionary(o => o.Id, _ => new Dictionary<string, FieldResolutionDto>(StringComparer.Ordinal));
        foreach (var field in PartnerFields.Names)
        {
            var source = survivor.Id;
            var winner = "survivor";
            if (choices.TryGetValue(field, out var chosen) && chosen != survivor.Id && !Blank(others.First(o => o.Id == chosen).Fields[field]))
            {
                source = chosen;
                winner = "absorbed";
            }
            else if (Blank(own[field]) && others.Where(o => !Blank(o.Fields[field])).Select(o => (Guid?)o.Id).FirstOrDefault() is { } filler)
            {
                source = filler;
                winner = "filled";
            }

            if (source != survivor.Id)
            {
                values[field] = others.First(o => o.Id == source).Fields[field];
            }

            foreach (var (otherId, otherFields) in others)
            {
                var theirs = otherFields[field];
                var differs = !Blank(theirs) && !string.Equals(theirs, own[field], StringComparison.Ordinal);
                if (otherId == source || (differs && source == survivor.Id))
                {
                    outcomes[otherId][field] = new FieldResolutionDto(
                        otherId == source ? winner : "survivor",
                        source,
                        PartnerFields.Mask(field, own[field]),
                        PartnerFields.Mask(field, values[field]));
                }
            }
        }

        return (values, outcomes);
    }

    private static bool Blank(string? value) => string.IsNullOrWhiteSpace(value);
}
