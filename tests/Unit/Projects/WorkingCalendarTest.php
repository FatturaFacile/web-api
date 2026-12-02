<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Projects\Wbs\WorkingCalendar;

it('skips weekends when counting working days', function (): void {
    $calendar = new WorkingCalendar('1111100');

    // Friday 2027-01-08 to Tuesday 2027-01-12: Fri, Mon, Tue.
    expect($calendar->span(CarbonImmutable::parse('2027-01-08'), CarbonImmutable::parse('2027-01-12')))->toBe(3)
        ->and($calendar->offset(CarbonImmutable::parse('2027-01-04'), CarbonImmutable::parse('2027-01-11')))->toBe(5);
});

it('adds working days across a weekend and snaps a weekend base forward', function (): void {
    $calendar = new WorkingCalendar('1111100');

    expect($calendar->addDays(CarbonImmutable::parse('2027-01-08'), 1)->toDateString())->toBe('2027-01-11')
        ->and($calendar->addDays(CarbonImmutable::parse('2027-01-09'), 0)->toDateString())->toBe('2027-01-11')
        ->and($calendar->addDays(CarbonImmutable::parse('2027-01-11'), -1)->toDateString())->toBe('2027-01-08');
});

it('honours explicit holidays', function (): void {
    $calendar = new WorkingCalendar('1111111', ['2027-01-06']);

    expect($calendar->isWorkingDay(CarbonImmutable::parse('2027-01-06')))->toBeFalse()
        ->and($calendar->addDays(CarbonImmutable::parse('2027-01-05'), 1)->toDateString())->toBe('2027-01-07');
});

it('behaves like plain calendar days with a seven-day week', function (): void {
    $calendar = new WorkingCalendar('1111111');

    expect($calendar->addDays(CarbonImmutable::parse('2027-01-04'), 10)->toDateString())->toBe('2027-01-14')
        ->and($calendar->span(CarbonImmutable::parse('2027-01-04'), CarbonImmutable::parse('2027-01-10')))->toBe(7);
});

it('falls back to Monday to Friday for an invalid or empty mask', function (): void {
    expect(WorkingCalendar::fromProject('0000000', null)->isWorkingDay(CarbonImmutable::parse('2027-01-09')))->toBeFalse()
        ->and(WorkingCalendar::fromProject('abc', null)->isWorkingDay(CarbonImmutable::parse('2027-01-04')))->toBeTrue()
        ->and(WorkingCalendar::fromProject(null, ['2027-01-04'])->isWorkingDay(CarbonImmutable::parse('2027-01-04')))->toBeFalse();
});
