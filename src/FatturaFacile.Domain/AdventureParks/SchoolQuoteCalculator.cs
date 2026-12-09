// <copyright file="SchoolQuoteCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Prices a school trip: how many accompanying teachers travel free, how many are charged, the picnic seats and the total. Free
/// teachers are one per "ratio" paying students plus the support teachers of the students with a disability, never more than the
/// teachers who come. A charged teacher pays like a student; a student with a disability does not pay.
/// </summary>
public sealed class SchoolQuoteCalculator
{
    private readonly int _freeRatio;

    private readonly int _freePerDisabled;

    /// <summary>
    /// Initializes a new instance of the <see cref="SchoolQuoteCalculator"/> class.
    /// </summary>
    /// <param name="freeRatio">The paying students per free teacher, at least 1.</param>
    /// <param name="freePerDisabled">The free teachers per student with a disability.</param>
    /// <exception cref="ArgumentOutOfRangeException">The ratio is below 1.</exception>
    public SchoolQuoteCalculator(int freeRatio = AdventureParksDefaults.TeacherFreeRatio, int freePerDisabled = AdventureParksDefaults.TeacherFreePerDisabled)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(freeRatio, 1);
        _freeRatio = freeRatio;
        _freePerDisabled = freePerDisabled;
    }

    /// <summary>Prices a trip.</summary>
    /// <param name="payingStudents">The paying students.</param>
    /// <param name="disabledStudents">The students with a disability.</param>
    /// <param name="accompanyingTeachers">The teachers who come.</param>
    /// <param name="pricesPerStudent">The price per student of every workshop selected.</param>
    /// <returns>The quote.</returns>
    public SchoolQuote Quote(int payingStudents, int disabledStudents, int accompanyingTeachers, IEnumerable<decimal> pricesPerStudent)
    {
        ArgumentNullException.ThrowIfNull(pricesPerStudent);
        var free = Math.Min(accompanyingTeachers, (payingStudents / _freeRatio) + (disabledStudents * _freePerDisabled));
        var charged = accompanyingTeachers - free;
        var heads = payingStudents + charged;
        var cents = 0L;
        foreach (var price in pricesPerStudent)
        {
            cents += (long)Math.Round(price * 100m, MidpointRounding.AwayFromZero) * heads;
        }

        return new SchoolQuote(free, charged, payingStudents + disabledStudents + accompanyingTeachers, cents / 100m);
    }
}
