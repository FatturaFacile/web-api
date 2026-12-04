<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\Services\CampaignWindowSelector;

const WTS_SWITCH = ['summer_from' => '03-15', 'winter_from' => '10-01'];

/**
 * @return list<string> "season:window:date" of every hit
 */
function wtsSeasonHits(string $today, array $windows = [30, 15, 0]): array
{
    return array_map(
        static fn (array $hit): string => $hit['season']->value.':'.$hit['window'].':'.$hit['switch_date']->toDateString(),
        (new CampaignWindowSelector)->seasonHits(CarbonImmutable::parse($today), $windows, WTS_SWITCH),
    );
}

test('a season window fires exactly on the configured day offsets before the switch date', function (): void {
    expect(wtsSeasonHits('2027-02-13'))->toBe(['summer:30:2027-03-15'])
        ->and(wtsSeasonHits('2027-02-28'))->toBe(['summer:15:2027-03-15'])
        ->and(wtsSeasonHits('2027-03-15'))->toBe(['summer:0:2027-03-15'])
        ->and(wtsSeasonHits('2027-02-14'))->toBe([])
        ->and(wtsSeasonHits('2027-03-16'))->toBe([]);
});

test('the winter switch is found in the autumn and the summer switch rolls over to the next year', function (): void {
    expect(wtsSeasonHits('2027-09-16'))->toBe(['winter:15:2027-10-01'])
        ->and(wtsSeasonHits('2027-09-01'))->toBe(['winter:30:2027-10-01'])
        ->and(wtsSeasonHits('2027-10-01'))->toBe(['winter:0:2027-10-01'])
        ->and(wtsSeasonHits('2027-12-01'))->toBe([])
        ->and(wtsSeasonHits('2027-12-01', [105]))->toBe(['summer:105:2028-03-15']);
});

test('an inspection window hits when the due date is exactly that many days away', function (): void {
    $selector = new CampaignWindowSelector;
    $due = CarbonImmutable::parse('2027-03-19');

    expect($selector->inspectionWindow(CarbonImmutable::parse('2027-01-18'), $due, [60, 30, 15]))->toBe(60)
        ->and($selector->inspectionWindow(CarbonImmutable::parse('2027-02-17'), $due, [60, 30, 15]))->toBe(30)
        ->and($selector->inspectionWindow(CarbonImmutable::parse('2027-02-18'), $due, [60, 30, 15]))->toBeNull()
        ->and($selector->inspectionWindow(CarbonImmutable::parse('2027-01-18'), null, [60, 30, 15]))->toBeNull()
        ->and($selector->inspectionWindow(CarbonImmutable::parse('2027-03-20'), $due, [60, 30, 15, 0]))->toBeNull();
});

test('a switch date of 29 February is clamped to the last day of February in common years', function (): void {
    $selector = new CampaignWindowSelector;

    expect($selector->nextOccurrence(CarbonImmutable::parse('2027-01-10'), '02-29')->toDateString())->toBe('2027-02-28')
        ->and($selector->nextOccurrence(CarbonImmutable::parse('2028-02-14'), '02-29')->toDateString())->toBe('2028-02-29')
        ->and($selector->nextOccurrence(CarbonImmutable::parse('2027-03-01'), '02-29')->toDateString())->toBe('2028-02-29')
        ->and(SeasonType::from('summer'))->toBe(SeasonType::SUMMER);
});
