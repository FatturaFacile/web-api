// <copyright file="SchoolBookingFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// The rules of the creation and of the change of a school booking (Laravel "SaveSchoolBookingRequest"): both take the same body.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class SchoolBookingFieldsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : SchoolBookingFields
{
    private const int MaxWorkshops = 20;

    private const int MaxStudents = 2000;

    private const int MaxTeachers = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="SchoolBookingFieldsValidator{TCommand}"/> class.
    /// </summary>
    protected SchoolBookingFieldsValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Text(context, command.InstituteName, "institute_name", SchoolBooking.InstituteNameMaxLength, required: true);
            Text(context, command.MechanographicCode, "mechanographic_code", SchoolBooking.MechanographicCodeMaxLength, required: false);
            Code(context, command.IpaOfficeCode, "ipa_office_code", SchoolBooking.IpaOfficeCodeLength, required: true);
            var split = !command.SplitPayment.HasValue || (command.SplitPayment.Value ?? false);
            Code(context, command.CigCode, "cig_code", SchoolBooking.CigCodeLength, required: split);
            Code(context, command.CupCode, "cup_code", SchoolBooking.CupCodeLength, required: false);
            if (command.SplitPayment.HasValue && command.SplitPayment.Value is null)
            {
                context.AddFailure("split_payment", "The split payment field is required.");
            }

            if (command.PicnicReserved.HasValue && command.PicnicReserved.Value is null)
            {
                context.AddFailure("picnic_reserved", "The picnic reserved field must be true or false.");
            }

            if (command.VisitDate.Value is null)
            {
                context.AddFailure("visit_date", "The visit date field is required.");
            }

            CheckTimes(context, command);
            CheckWorkshops(context, command.WorkshopIds);
            Number(context, command.PayingStudents, "paying_students", 1, MaxStudents, required: true);
            Number(context, command.DisabledStudents, "disabled_students", 0, MaxStudents, required: false);
            Number(context, command.AccompanyingTeachers, "accompanying_teachers", 0, MaxTeachers, required: false);
        });
    }

    private static string Label(string name) => name.Replace('_', ' ');

    private static void Text(ValidationContext<TCommand> context, Optional<string?> field, string name, int max, bool required)
    {
        if (field.Value is not { } value)
        {
            if (required)
            {
                context.AddFailure(name, $"The {Label(name)} field is required.");
            }

            return;
        }

        if (value.Length > max)
        {
            context.AddFailure(name, $"The {Label(name)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void Code(ValidationContext<TCommand> context, Optional<string?> field, string name, int size, bool required)
    {
        if (field.Value is not { } value)
        {
            if (required)
            {
                context.AddFailure(name, $"The {Label(name)} field is required.");
            }

            return;
        }

        if (!value.All(char.IsLetterOrDigit))
        {
            context.AddFailure(name, $"The {Label(name)} field must only contain letters and numbers.");
        }

        if (value.Length != size)
        {
            context.AddFailure(name, $"The {Label(name)} field must be {size.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void Number(ValidationContext<TCommand> context, Optional<int?> field, string name, int min, int max, bool required)
    {
        if (field.Value is not { } value)
        {
            if (required)
            {
                context.AddFailure(name, $"The {Label(name)} field is required.");
            }

            return;
        }

        if (value < min)
        {
            context.AddFailure(name, $"The {Label(name)} field must be at least {min.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (value > max)
        {
            context.AddFailure(name, $"The {Label(name)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    private static void CheckTimes(ValidationContext<TCommand> context, TCommand command)
    {
        var start = Time(context, command.StartTime, "start_time");
        var end = Time(context, command.EndTime, "end_time");
        if (start is not null && end is not null && SlotWindow.ToMinutes(end) <= SlotWindow.ToMinutes(start))
        {
            context.AddFailure("end_time", "The end time field must be a time after start time.");
        }
    }

    private static string? Time(ValidationContext<TCommand> context, Optional<string?> field, string name)
    {
        if (field.Value is not { } value)
        {
            context.AddFailure(name, $"The {Label(name)} field is required.");
            return null;
        }

        if (!SlotWindow.IsValidTime(value))
        {
            context.AddFailure(name, $"The {Label(name)} field must match the format H:i.");
            return null;
        }

        return value;
    }

    private static void CheckWorkshops(ValidationContext<TCommand> context, Optional<IReadOnlyList<string>?> field)
    {
        if (field.Value is not { } ids)
        {
            context.AddFailure("workshop_ids", "The workshop ids field is required.");
            return;
        }

        if (ids.Count == 0)
        {
            context.AddFailure("workshop_ids", "The workshop ids field must have at least 1 items.");
        }
        else if (ids.Count > MaxWorkshops)
        {
            context.AddFailure("workshop_ids", "The workshop ids field must not have more than 20 items.");
        }

        var seen = new HashSet<Guid>();
        for (var index = 0; index < ids.Count; index++)
        {
            var key = string.Create(CultureInfo.InvariantCulture, $"workshop_ids.{index}");
            if (!Guid.TryParseExact(ids[index], "D", out var id))
            {
                context.AddFailure(key, $"The {key.Replace('_', ' ')} field must be a valid UUID.");
            }
            else if (!seen.Add(id))
            {
                context.AddFailure(key, $"The {key.Replace('_', ' ')} field has a duplicate value.");
            }
        }
    }
}
