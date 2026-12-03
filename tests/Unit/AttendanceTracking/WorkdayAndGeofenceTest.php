<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Services\GeofenceVerificationService;
use Modules\AttendanceTracking\Domain\Services\HolidayCalendar;
use Modules\AttendanceTracking\Domain\Services\WorkdayCalculator;
use Modules\AttendanceTracking\Domain\ValueObjects\GeofenceSite;
use Modules\AttendanceTracking\Domain\ValueObjects\PunchEvent;

/**
 * @param  list<array{0: ClockEventType, 1: string}>  $punches  event type and UTC instant
 * @return list<PunchEvent>
 */
function atPunches(array $punches): array
{
    return array_map(static fn (array $punch): PunchEvent => new PunchEvent($punch[0], CarbonImmutable::parse($punch[1], 'UTC')), $punches);
}

function atCalculator(): WorkdayCalculator
{
    return new WorkdayCalculator(new HolidayCalendar);
}

test('a day with a break adds up the work intervals and the break', function (): void {
    $facts = atCalculator()->calculate(atPunches([
        [ClockEventType::ClockIn, '2027-01-19 07:00:00'],
        [ClockEventType::BreakStart, '2027-01-19 11:00:00'],
        [ClockEventType::BreakEnd, '2027-01-19 12:00:00'],
        [ClockEventType::ClockOut, '2027-01-19 16:00:00'],
    ]), Jurisdiction::Switzerland);

    expect($facts->workedMinutes)->toBe(480)
        ->and($facts->breakMinutes)->toBe(60)
        ->and($facts->open)->toBeFalse()
        ->and($facts->firstInAt?->format('H:i'))->toBe('07:00')
        ->and($facts->lastOutAt?->format('H:i'))->toBe('16:00')
        ->and($facts->nightMinutes)->toBe(0)
        ->and($facts->simplified)->toBeFalse();
});

test('the punches are read in time order whatever the order they are given in', function (): void {
    $facts = atCalculator()->calculate(atPunches([
        [ClockEventType::ClockOut, '2027-01-19 15:00:00'],
        [ClockEventType::ClockIn, '2027-01-19 07:00:00'],
    ]), Jurisdiction::Italy);

    expect($facts->workedMinutes)->toBe(480);
});

test('a repeated tap and a clock out without a shift never double or invent time', function (): void {
    $facts = atCalculator()->calculate(atPunches([
        [ClockEventType::ClockOut, '2027-01-19 06:00:00'],
        [ClockEventType::ClockIn, '2027-01-19 07:00:00'],
        [ClockEventType::ClockIn, '2027-01-19 07:00:30'],
        [ClockEventType::BreakEnd, '2027-01-19 08:00:00'],
        [ClockEventType::ClockOut, '2027-01-19 11:00:00'],
    ]), Jurisdiction::Switzerland);

    expect($facts->workedMinutes)->toBe(240)->and($facts->breakMinutes)->toBe(0);
});

test('a shift without a clock out is open and adds nothing', function (): void {
    $facts = atCalculator()->calculate(atPunches([[ClockEventType::ClockIn, '2027-01-19 07:00:00']]), Jurisdiction::Switzerland);

    expect($facts->open)->toBeTrue()->and($facts->workedMinutes)->toBe(0)->and($facts->lastOutAt)->toBeNull();
});

test('a clock out during a break closes the break', function (): void {
    $facts = atCalculator()->calculate(atPunches([
        [ClockEventType::ClockIn, '2027-01-19 07:00:00'],
        [ClockEventType::BreakStart, '2027-01-19 11:00:00'],
        [ClockEventType::ClockOut, '2027-01-19 11:30:00'],
    ]), Jurisdiction::Switzerland);

    expect($facts->workedMinutes)->toBe(240)->and($facts->breakMinutes)->toBe(30)->and($facts->open)->toBeFalse();
});

test('a night shift across midnight counts the minutes inside the night window of the jurisdiction', function (): void {
    // 22:30 -> 06:30 local (UTC+1): Swiss night is 23:00-06:00 = 420 minutes, Italian night 22:00-06:00 = 450 of the shift.
    $punches = atPunches([[ClockEventType::ClockIn, '2027-01-19 21:30:00'], [ClockEventType::ClockOut, '2027-01-20 05:30:00']]);

    expect(atCalculator()->calculate($punches, Jurisdiction::Switzerland)->nightMinutes)->toBe(420)
        ->and(atCalculator()->calculate($punches, Jurisdiction::Italy)->nightMinutes)->toBe(450)
        ->and(atCalculator()->calculate($punches, Jurisdiction::Switzerland)->workedMinutes)->toBe(480);
});

test('Sunday and public holiday minutes are counted minute by minute in local time', function (): void {
    // Saturday 22:00 -> Sunday 02:00 local: the two hours after midnight are Sunday work.
    $saturdayNight = atPunches([[ClockEventType::ClockIn, '2027-01-23 21:00:00'], [ClockEventType::ClockOut, '2027-01-24 01:00:00']]);
    $sunday = atPunches([[ClockEventType::ClockIn, '2027-01-24 07:00:00'], [ClockEventType::ClockOut, '2027-01-24 11:00:00']]);
    // Epiphany is a public holiday in Italy, an ordinary Wednesday in Switzerland.
    $epiphany = atPunches([[ClockEventType::ClockIn, '2027-01-06 07:00:00'], [ClockEventType::ClockOut, '2027-01-06 11:00:00']]);

    expect(atCalculator()->calculate($saturdayNight, Jurisdiction::Switzerland)->sundayHolidayMinutes)->toBe(120)
        ->and(atCalculator()->calculate($sunday, Jurisdiction::Switzerland)->sundayHolidayMinutes)->toBe(240)
        ->and(atCalculator()->calculate($epiphany, Jurisdiction::Italy)->sundayHolidayMinutes)->toBe(240)
        ->and(atCalculator()->calculate($epiphany, Jurisdiction::Switzerland)->sundayHolidayMinutes)->toBe(0);
});

test('a simplified daily entry is the duration of the day without punches', function (): void {
    $entry = [new PunchEvent(ClockEventType::SimplifiedDailyEntry, CarbonImmutable::parse('2027-01-24 11:00:00', 'UTC'), 420)];
    $facts = atCalculator()->calculate($entry, Jurisdiction::Switzerland);

    expect($facts->simplified)->toBeTrue()
        ->and($facts->workedMinutes)->toBe(420)
        ->and($facts->breakMinutes)->toBe(0)
        ->and($facts->firstInAt)->toBeNull()
        ->and($facts->sundayHolidayMinutes)->toBe(420);
});

test('the public holidays of each jurisdiction follow Easter', function (): void {
    $calendar = new HolidayCalendar;

    expect(HolidayCalendar::easterSunday(2027)->format('Y-m-d'))->toBe('2027-03-28')
        ->and($calendar->holidays(Jurisdiction::Italy, 2027))->toContain('2027-03-29', '2027-04-25', '2027-06-02', '2027-12-08')
        ->and($calendar->holidays(Jurisdiction::Switzerland, 2027))->toContain('2027-03-26', '2027-03-29', '2027-05-06', '2027-05-17', '2027-08-01')
        ->and($calendar->isSundayOrHoliday(Jurisdiction::Italy, CarbonImmutable::parse('2027-03-29', 'UTC')))->toBeTrue()
        ->and($calendar->isSundayOrHoliday(Jurisdiction::Switzerland, CarbonImmutable::parse('2027-06-02', 'UTC')))->toBeFalse()
        ->and($calendar->isSundayOrHoliday(Jurisdiction::Switzerland, CarbonImmutable::parse('2027-01-24', 'UTC')))->toBeTrue();
});

test('the haversine distance matches the known distance between two cities', function (): void {
    $distance = (new GeofenceVerificationService)->distanceMeters(47.3779, 8.5403, 46.9480, 7.4474);

    expect($distance)->toBeGreaterThan(94000.0)->toBeLessThan(97000.0)
        ->and((new GeofenceVerificationService)->distanceMeters(47.0, 8.0, 47.0, 8.0))->toBe(0.0);
});

test('a position inside the radius is on site and outside it is not', function (): void {
    $service = new GeofenceVerificationService;
    $sites = [new GeofenceSite('site-a', 47.3769, 8.5417, 100)];

    $inside = $service->verify($sites, 47.37735, 8.5417);
    $outside = $service->verify($sites, 47.3789, 8.5417);

    expect($inside->withinGeofence)->toBeTrue()->and($inside->siteId)->toBe('site-a')->and($inside->distanceMeters)->toBe(50)->and($inside->verified())->toBeTrue()
        ->and($outside->withinGeofence)->toBeFalse()->and($outside->verified())->toBeFalse()->and($outside->siteId)->toBe('site-a')->and($outside->distanceMeters)->toBe(222);
});

test('the Wi-Fi network of a site verifies a punch without a position, ignoring case and spaces', function (): void {
    $service = new GeofenceVerificationService;
    $sites = [new GeofenceSite('site-a', 47.3769, 8.5417, 100, ['Corp-WiFi']), new GeofenceSite('site-b', 46.0, 8.9, 100, ['Branch'])];

    $match = $service->verify($sites, null, null, ' corp-wifi ');

    expect($match->wifiMatched)->toBeTrue()->and($match->withinGeofence)->toBeFalse()->and($match->siteId)->toBe('site-a')->and($match->distanceMeters)->toBeNull()->and($match->verified())->toBeTrue()
        ->and($service->verify($sites, null, null, 'Guest')->verified())->toBeFalse();
});

test('the closest site that holds the position wins and a preferred site narrows the check', function (): void {
    $service = new GeofenceVerificationService;
    $sites = [new GeofenceSite('wide', 47.3769, 8.5417, 1000), new GeofenceSite('near', 47.3770, 8.5417, 100)];

    expect($service->verify($sites, 47.37701, 8.5417)->siteId)->toBe('near')
        ->and($service->verify($sites, 47.37701, 8.5417, null, 'wide')->siteId)->toBe('wide')
        ->and($service->verify($sites, 47.37701, 8.5417, null, 'unknown')->siteId)->toBeNull();
});

test('a punch without a position and a network matches nothing', function (): void {
    $match = (new GeofenceVerificationService)->verify([new GeofenceSite('a', 47.0, 8.0, 100)], null, null);

    expect($match->siteId)->toBeNull()->and($match->verified())->toBeFalse()->and($match->distanceMeters)->toBeNull();
});
