// <copyright file="QuoteSchoolBookingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Validates the quote of a school trip (Laravel "SchoolQuoteRequest").
/// </summary>
public sealed class QuoteSchoolBookingQueryValidator : AbstractValidator<QuoteSchoolBookingQuery>
{
    private const int MaxWorkshops = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="QuoteSchoolBookingQueryValidator"/> class.
    /// </summary>
    public QuoteSchoolBookingQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            Number(context, query.PayingStudents, "paying_students", 2000, required: true);
            Number(context, query.DisabledStudents, "disabled_students", 2000, required: false);
            Number(context, query.AccompanyingTeachers, "accompanying_teachers", 500, required: false);
            if (query.WorkshopIds is not { } ids)
            {
                return;
            }

            if (ids.Count > MaxWorkshops)
            {
                context.AddFailure("workshop_ids", "The workshop ids field must not have more than 20 items.");
            }

            for (var index = 0; index < ids.Count; index++)
            {
                if (!Guid.TryParseExact(ids[index], "D", out _))
                {
                    var key = string.Create(CultureInfo.InvariantCulture, $"workshop_ids.{index}");
                    context.AddFailure(key, $"The {key.Replace('_', ' ')} field must be a valid UUID.");
                }
            }
        });
    }

    private static void Number(ValidationContext<QuoteSchoolBookingQuery> context, string? text, string name, int max, bool required)
    {
        var label = name.Replace('_', ' ');
        if (string.IsNullOrWhiteSpace(text))
        {
            if (required)
            {
                context.AddFailure(name, $"The {label} field is required.");
            }

            return;
        }

        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
        {
            context.AddFailure(name, $"The {label} field must be an integer.");
        }
        else if (value < 0)
        {
            context.AddFailure(name, $"The {label} field must be at least 0.");
        }
        else if (value > max)
        {
            context.AddFailure(name, $"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
