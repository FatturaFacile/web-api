// <copyright file="TravelExpenseItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Travel;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Travel;
using FatturaFacile.Infrastructure.Travel;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules, validators, errors and mapping of travel expense part 2: the itinerary, mileage claims, expenses and workflow.</summary>
public sealed class TravelExpenseItemsTests
{
    private static readonly DateOnly Monday = new(2027, 6, 14);

    /// <summary>The mileage amount is the kilometres, doubled for a round trip, times the rate, rounded half up to the cent.</summary>
    [Fact]
    public void MileageAmount_DoublesARoundTrip_AndRoundsToTheCent()
    {
        Assert.Equal(4.22m, TravelRules.MileageAmount(10.55m, 0.4m, roundTrip: false));
        Assert.Equal(8.44m, TravelRules.MileageAmount(10.55m, 0.4m, roundTrip: true));
        Assert.Equal(0.01m, TravelRules.MileageAmount(0.05m, 0.1m, roundTrip: false));
        Assert.Equal(0.57m, TravelRules.MileageAmount(1m, 0.565m, roundTrip: false));
    }

    /// <summary>A draft, approved or completed trip is being worked on; the others are not.</summary>
    [Fact]
    public void Working_StatusesAreDraftApprovedAndCompleted()
    {
        Assert.All([TravelTripStatuses.Draft, TravelTripStatuses.Approved, TravelTripStatuses.Completed], s => Assert.True(TravelTripStatuses.IsWorking(s)));
        Assert.All([TravelTripStatuses.Submitted, TravelTripStatuses.Rejected, TravelTripStatuses.Reconciled, "other"], s => Assert.False(TravelTripStatuses.IsWorking(s)));
    }

    /// <summary>The leg and the mileage claim are mapped and the presenter sorts them.</summary>
    [Fact]
    public void Presenter_SortsTheLegs_AndTheClaims()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<TravelMappingProfile>(), NullLoggerFactory.Instance);
        var presenter = new TravelTripPresenter(configuration.CreateMapper(), new KnownUserDirectory());
        var trip = new TravelTrip { UserId = Guid.NewGuid() };
        TravelLeg[] legs =
        [
            new() { Sequence = 2, LegType = TravelLegTypes.Hotel, ToLocation = "Hotel", BookedCost = 90m, BookingStatus = TravelBookingStatuses.Booked },
            new() { Sequence = 1, LegType = TravelLegTypes.Train, ToLocation = "Zurich", DepartsAt = new DateTime(2027, 6, 14, 8, 0, 0, DateTimeKind.Utc) },
        ];
        TravelMileageClaim[] claims =
        [
            new() { TravelDate = Monday.AddDays(1), FromLocation = "B", ToLocation = "C", Amount = 5m, DistanceKm = 10m, RatePerKm = 0.5m, RoundTrip = true },
            new() { TravelDate = Monday, FromLocation = "A", ToLocation = "B", Amount = 3m },
        ];

        var view = presenter.PresentDetail(trip, new Dictionary<Guid, string>(), legs, claims);

        Assert.Equal(["Zurich", "Hotel"], view.Legs!.Select(l => l.ToLocation));
        Assert.Equal(TravelBookingStatuses.Booked, view.Legs![1].BookingStatus);
        Assert.Equal(90m, view.Legs[1].BookedCost);
        Assert.Equal(["A", "B"], view.MileageClaims!.Select(c => c.FromLocation));
        Assert.True(view.MileageClaims![1].RoundTrip);
        Assert.Equal(0.5m, view.MileageClaims[1].RatePerKm);
        Assert.Empty(view.PerDiemDays!);
        Assert.Null(view.Employee);
    }

    /// <summary>An empty leg is refused field by field.</summary>
    [Fact]
    public void LegValidator_RefusesAnEmptyLeg()
    {
        var result = new SaveLegCommandValidator().Validate(new SaveLegCommand());

        Assert.Equal(["leg_type", "to_location"], Fields(result).Order(StringComparer.Ordinal));
    }

    /// <summary>The out-of-range values of a leg are refused.</summary>
    [Fact]
    public void LegValidator_RefusesOutOfRangeValues()
    {
        var departs = new DateTime(2027, 6, 14, 10, 0, 0, DateTimeKind.Utc);
        var result = new SaveLegCommandValidator().Validate(new SaveLegCommand
        {
            LegType = "boat",
            Sequence = 1000,
            FromLocation = new string('f', 151),
            ToLocation = new string('t', 151),
            DepartsAt = departs,
            ArrivesAt = departs.AddHours(-1),
            Provider = new string('p', 151),
            BookingReference = new string('r', 61),
            BookingStatus = "lost",
            BookedCost = -1m,
            Currency = "USD",
            Notes = new string('n', 2001),
        });

        Assert.Equal(
            ["arrives_at", "booked_cost", "booking_reference", "booking_status", "currency", "from_location", "leg_type", "notes", "provider", "sequence", "to_location"],
            Fields(result).Order(StringComparer.Ordinal));
    }

    /// <summary>A complete leg, and a leg with the lowest sequence and a zero cost, are accepted.</summary>
    [Fact]
    public void LegValidator_AcceptsACompleteLeg()
    {
        var departs = new DateTime(2027, 6, 14, 10, 0, 0, DateTimeKind.Utc);

        Assert.True(new SaveLegCommandValidator().Validate(new SaveLegCommand { LegType = "flight", ToLocation = "Berlin" }).IsValid);
        Assert.True(new SaveLegCommandValidator().Validate(new SaveLegCommand
        {
            LegType = "hotel",
            Sequence = 1,
            ToLocation = "Berlin",
            DepartsAt = departs,
            ArrivesAt = departs,
            BookingStatus = "planned",
            BookedCost = 0m,
            Currency = "CHF",
        }).IsValid);
    }

    /// <summary>An empty mileage claim is refused field by field.</summary>
    [Fact]
    public void MileageClaimValidator_RefusesAnEmptyClaim()
    {
        var result = new CreateMileageClaimCommandValidator().Validate(new CreateMileageClaimCommand());

        Assert.Equal(
            ["distance_km", "from_location", "to_location", "travel_date", "vehicle_type"],
            Fields(result).Order(StringComparer.Ordinal));
    }

    /// <summary>The out-of-range values of a mileage claim are refused.</summary>
    [Fact]
    public void MileageClaimValidator_RefusesOutOfRangeValues()
    {
        var tooMuch = new CreateMileageClaimCommandValidator().Validate(new CreateMileageClaimCommand
        {
            TravelDate = Monday,
            FromLocation = new string('f', 151),
            ToLocation = "B",
            VehicleType = "tank",
            DistanceKm = 100_000m,
            Notes = new string('n', 501),
        });
        var none = new CreateMileageClaimCommandValidator().Validate(new CreateMileageClaimCommand
        {
            TravelDate = Monday,
            FromLocation = "A",
            ToLocation = "B",
            VehicleType = "car",
            DistanceKm = 0m,
        });
        var fine = new CreateMileageClaimCommandValidator().Validate(new CreateMileageClaimCommand
        {
            TravelDate = Monday,
            FromLocation = "A",
            ToLocation = "B",
            VehicleType = "bicycle",
            DistanceKm = 99_999m,
        });

        Assert.Equal(["distance_km", "from_location", "notes", "vehicle_type"], Fields(tooMuch).Order(StringComparer.Ordinal));
        Assert.Equal(["distance_km"], Fields(none));
        Assert.True(fine.IsValid);
    }

    /// <summary>The approval refuses a negative or huge advance and accepts none.</summary>
    [Fact]
    public void ApproveValidator_ChecksTheAdvance()
    {
        Assert.Equal(["advance_amount"], Fields(new ApproveTripCommandValidator().Validate(new ApproveTripCommand(Guid.NewGuid(), -1m))));
        Assert.Equal(["advance_amount"], Fields(new ApproveTripCommandValidator().Validate(new ApproveTripCommand(Guid.NewGuid(), 1_000_000_000_000m))));
        Assert.True(new ApproveTripCommandValidator().Validate(new ApproveTripCommand(Guid.NewGuid(), null)).IsValid);
        Assert.True(new ApproveTripCommandValidator().Validate(new ApproveTripCommand(Guid.NewGuid(), 0m)).IsValid);
    }

    /// <summary>The advance payment needs a day and the expense link needs an expense.</summary>
    [Fact]
    public void SmallValidators_RequireTheirField()
    {
        Assert.Equal(["paid_at"], Fields(new MarkAdvancePaidCommandValidator().Validate(new MarkAdvancePaidCommand(Guid.NewGuid(), null))));
        Assert.True(new MarkAdvancePaidCommandValidator().Validate(new MarkAdvancePaidCommand(Guid.NewGuid(), Monday)).IsValid);
        Assert.Equal(["expense_id"], Fields(new LinkTripExpenseCommandValidator().Validate(new LinkTripExpenseCommand(Guid.NewGuid(), null))));
        Assert.True(new LinkTripExpenseCommandValidator().Validate(new LinkTripExpenseCommand(Guid.NewGuid(), Guid.NewGuid())).IsValid);
    }

    /// <summary>The update of a trip applies the rules of the request of a trip.</summary>
    [Fact]
    public void UpdateValidator_AppliesTheTripRules()
    {
        var empty = new UpdateTripCommandValidator().Validate(new UpdateTripCommand(Guid.NewGuid(), new CreateTripCommand()));
        var valid = new UpdateTripCommandValidator().Validate(new UpdateTripCommand(Guid.NewGuid(), new CreateTripCommand
        {
            Purpose = "Fair",
            DestinationCity = "Milan",
            DestinationCountry = "IT",
            StartDate = Monday,
            EndDate = Monday,
        }));

        Assert.Equal(["destination_city", "destination_country", "end_date", "purpose", "start_date"], Fields(empty).Order(StringComparer.Ordinal));
        Assert.True(valid.IsValid);
    }

    /// <summary>The errors carry their code, the field and the values of the message.</summary>
    [Fact]
    public void Errors_CarryTheirCodeAndParameters()
    {
        var transition = TravelErrors.InvalidTransition("draft", "approved");
        Assert.Equal("travel_trip_invalid_transition", transition.Code);
        Assert.Equal("status", transition.Field);
        Assert.Equal("draft", transition.Parameters["from"]);
        Assert.Equal("approved", transition.Parameters["to"]);
        Assert.Equal(2027, TravelErrors.MileageRateMissing("IT", 2027).Parameters["year"]);
        Assert.Equal("CHF", TravelErrors.LegCurrencyMismatch("CHF").Parameters["trip"]);
        Assert.Equal("USD", TravelErrors.ExpenseCurrencyMismatch("USD", "EUR").Parameters["expense"]);
        Assert.Equal("EUR", TravelErrors.MileageCurrencyMismatch("CHF", "EUR").Parameters["trip"]);

        FieldRuleViolationException[] rules =
        [
            TravelErrors.TripNotEditable(), TravelErrors.OnlyDraftEditable(), TravelErrors.OnlyDraftDeletable(), TravelErrors.NotStarted(),
            TravelErrors.AdvanceNotPayableNow(), TravelErrors.AdvanceNone(), TravelErrors.AdvanceAlreadyPaid(), TravelErrors.LegHotelNeedsDates(),
            TravelErrors.MileageDateOutsideTrip(), TravelErrors.ExpenseNotFound(), TravelErrors.ExpenseOtherEmployee(), TravelErrors.ExpenseNotReimbursable(),
            TravelErrors.ExpenseRejected(), TravelErrors.ExpenseDateOutsideTrip(), TravelErrors.ExpenseAlreadyLinked(),
        ];
        Assert.All(rules, e => Assert.StartsWith("travel_", e.Code, StringComparison.Ordinal));
        Assert.Equal(rules.Length, rules.Select(e => e.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("travel_leg_not_found", TravelErrors.LegNotFound().Code);
        Assert.Equal("travel_mileage_claim_not_found", TravelErrors.MileageClaimNotFound().Code);
        Assert.Equal("travel_expense_link_not_found", TravelErrors.ExpenseLinkNotFound().Code);
    }

    /// <summary>While the expenses feature is not migrated the company has no expense to link.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnavailableExpenseSource_HasNoExpenses()
    {
        var source = new UnavailableTravelExpenseSource();

        Assert.Null(await source.FindAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Empty(await source.ListAsync([Guid.NewGuid()], CancellationToken.None));
    }

    private static IReadOnlyList<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(x => x.PropertyName).Distinct(StringComparer.Ordinal)];
}
