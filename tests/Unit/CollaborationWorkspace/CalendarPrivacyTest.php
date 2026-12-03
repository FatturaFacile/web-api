<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventPrivacyMasker;

test('a leave is published as an all-day Out of Office block with no reason, description or place', function (): void {
    $masker = new CalendarEventPrivacyMasker;

    $event = $masker->maskLeave(CarbonImmutable::parse('2026-12-07 13:30'), CarbonImmutable::parse('2026-12-09 08:00'), 'Out of Office');

    expect($event->summary)->toBe('Out of Office')
        ->and($event->description)->toBe('')
        ->and($event->location)->toBeNull()
        ->and($event->allDay)->toBeTrue()
        ->and($event->showAs)->toBe('oof')
        ->and($event->start->toDateString())->toBe('2026-12-07')
        ->and($event->end->toDateString())->toBe('2026-12-10')
        ->and($masker->isMasked($event, 'Out of Office'))->toBeTrue();
});

test('the masked leave never leaks the sensitive reason of the absence', function (): void {
    $masker = new CalendarEventPrivacyMasker;
    $event = $masker->maskLeave(CarbonImmutable::parse('2026-12-07'), CarbonImmutable::parse('2026-12-07'), 'Out of Office');

    expect($masker->leaks($event, ['sick leave', 'Accident', 'chemotherapy']))->toBeFalse();

    $leaking = new CalendarEventContent('Sick leave - flu', '', CarbonImmutable::parse('2026-12-07'), CarbonImmutable::parse('2026-12-08'), true);

    expect($masker->leaks($leaking, ['sick LEAVE']))->toBeTrue()
        ->and($masker->isMasked($leaking, 'Out of Office'))->toBeFalse();
});

test('the content hash ignores line-ending noise and availability so an echo of our own write is recognised', function (): void {
    $start = CarbonImmutable::parse('2026-12-07 09:00', 'UTC');
    $end = CarbonImmutable::parse('2026-12-07 10:00', 'UTC');

    $ours = new CalendarEventContent('Visit', "Line 1\r\nLine 2 ", $start, $end, false, 'Lugano', 'busy');
    $echo = new CalendarEventContent(' Visit', "Line 1\nLine 2", $start, $end, false, 'Lugano', 'tentative');
    $changed = new CalendarEventContent('Visit', "Line 1\nLine 2", $start, $end->addHour(), false, 'Lugano');

    expect($ours->hash())->toBe($echo->hash())
        ->and($ours->hash())->not->toBe($changed->hash())
        ->and($ours->hash())->toHaveLength(64);
});
