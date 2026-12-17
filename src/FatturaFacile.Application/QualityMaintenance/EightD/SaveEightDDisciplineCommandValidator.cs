// <copyright file="SaveEightDDisciplineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="SaveEightDDisciplineCommand"/> by discipline.</summary>
public sealed class SaveEightDDisciplineCommandValidator : AbstractValidator<SaveEightDDisciplineCommand>
{
    private const int MaxList = 50;

    private const int MaxText = 2000;

    private static readonly string[] ShortAnswers = ["when", "how_many"];

    /// <summary>Initializes a new instance of the <see cref="SaveEightDDisciplineCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public SaveEightDDisciplineCommandValidator(EightDValidation rules)
    {
        this.Check(Check);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await rules.CheckMemberAsync(failures, "leader_id", command.LeaderId.Value, cancellationToken).ConfigureAwait(false);
            for (var index = 0; index < command.Members.Count; index++)
            {
                await rules.CheckMemberAsync(failures, Key("members", index, "user_id"), command.Members[index].UserId, cancellationToken).ConfigureAwait(false);
            }

            for (var index = 0; index < command.Steps.Count; index++)
            {
                await rules.CheckMemberAsync(failures, Key("actions", index, "responsible_id"), command.Steps[index].ResponsibleId, cancellationToken).ConfigureAwait(false);
            }
        });
    }

    private static string Key(string list, int index, string field) => list + "." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static void Size(ICollection<ValidationFailure> failures, string field, int count, int max)
    {
        if (count > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not have more than {max.ToString(CultureInfo.InvariantCulture)} items.");
        }
    }

    private static void Entry(ICollection<ValidationFailure> failures, string field, string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required and must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void Check(SaveEightDDisciplineCommand command, ICollection<ValidationFailure> failures)
    {
        switch (command.Discipline)
        {
            case 1:
                _ = ContractRules.Filled(failures, "leader_id", command.LeaderId, Presence.Required);
                Size(failures, "members", command.Members.Count, 30);
                CheckMembers(failures, command.Members);
                break;
            case 2:
                foreach (var (question, answer) in command.Answers)
                {
                    if (answer?.Length > (ShortAnswers.Contains(question, StringComparer.Ordinal) ? 200 : MaxText))
                    {
                        ContractRules.Add(failures, question, $"The {ContractRules.Label(question)} field is too long.");
                    }
                }

                break;
            case 3:
                Size(failures, "actions", command.Steps.Count, MaxList);
                for (var index = 0; index < command.Steps.Count; index++)
                {
                    Entry(failures, Key("actions", index, "description"), command.Steps[index].Description, MaxText);
                }

                break;
            case 4:
                CheckRootCause(failures, command);
                break;
            case 5 or 6:
                ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 10_000);
                break;
            case 7:
                CheckPrevention(failures, command.Items);
                break;
            default:
                ContractRules.Text(failures, "recognition_notes", command.RecognitionNotes, Presence.Optional, 10_000);
                break;
        }
    }

    private static void CheckMembers(ICollection<ValidationFailure> failures, IReadOnlyList<EightDTeamMember> members)
    {
        for (var index = 0; index < members.Count; index++)
        {
            if (members[index].UserId is null)
            {
                ContractRules.Add(failures, Key("members", index, "user_id"), "The user id field is required.");
            }

            if (members[index].Role?.Length > 80)
            {
                ContractRules.Add(failures, Key("members", index, "role"), "The role field must not be greater than 80 characters.");
            }
        }
    }

    private static void CheckRootCause(ICollection<ValidationFailure> failures, SaveEightDDisciplineCommand command)
    {
        Size(failures, "why_chain", command.WhyChain.Count, 5);
        if (command.WhyChain.Any(x => x.Length > 1000))
        {
            ContractRules.Add(failures, "why_chain", "Each why must not be greater than 1000 characters.");
        }

        if (command.Ishikawa.Any(x => !QualityVocabulary.IshikawaCategories.Contains(x.Key, StringComparer.Ordinal) || x.Value.Any(v => v.Length > 500)))
        {
            ContractRules.Add(failures, "ishikawa", "The selected ishikawa is invalid.");
        }

        ContractRules.Text(failures, "escape_point", command.EscapePoint, Presence.Optional, MaxText);
    }

    private static void CheckPrevention(ICollection<ValidationFailure> failures, IReadOnlyList<EightDPreventionItem> items)
    {
        Size(failures, "items", items.Count, MaxList);
        for (var index = 0; index < items.Count; index++)
        {
            if (!QualityVocabulary.MeasureTypes.Contains(items[index].Type, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, Key("items", index, "type"), "The selected type is invalid.");
            }

            Entry(failures, Key("items", index, "description"), items[index].Description, MaxText);
        }
    }
}
