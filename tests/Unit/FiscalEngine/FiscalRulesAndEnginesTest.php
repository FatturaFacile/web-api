<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Database\Seeders\FiscalRulesReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\FiscalEngine\Contracts\FiscalEngineInterface;
use Modules\FiscalEngine\Engines\FiscalEngineFactory;
use Modules\FiscalEngine\Engines\ItalianFiscalEngine;
use Modules\FiscalEngine\Engines\SwissFiscalEngine;
use Modules\FiscalEngine\Exceptions\FiscalEngineException;
use Modules\FiscalEngine\Models\FiscalRule;
use Modules\FiscalEngine\Repositories\FiscalRuleRepository;
use Modules\SwissVat\Services\SwissVatRateCatalogService;

uses(RefreshDatabase::class);

test('the Swiss VAT rates switch at the 2024-01-01 boundary from the rule table', function (): void {
    $catalog = new SwissVatRateCatalogService;

    $before = $catalog->ratesForDate(CarbonImmutable::parse('2023-12-31'));
    $after = $catalog->ratesForDate(CarbonImmutable::parse('2024-01-01'));
    $legacy = $catalog->ratesForDate(CarbonImmutable::parse('2017-12-31'));

    expect([$before['standard'], $before['reduced'], $before['accommodation']])->toBe(['7.70', '2.50', '3.70'])
        ->and($before['boxes']['standard'])->toBe('302')
        ->and([$after['standard'], $after['reduced'], $after['accommodation']])->toBe(['8.10', '2.60', '3.80'])
        ->and($after['boxes']['standard'])->toBe('303')
        ->and([$legacy['standard'], $legacy['reduced'], $legacy['accommodation']])->toBe(['8.00', '2.50', '3.80'])
        ->and($legacy['boxes']['standard'])->toBe('301');
});

test('a new rate period is a new row: no code change moves the lookup', function (): void {
    FiscalRule::query()->create([
        'tenant_id' => null, 'country' => 'CH', 'rule_type' => FiscalRule::TypeVatRate, 'code' => 'standard',
        'value_decimal' => '8.500000', 'valid_from' => '2031-01-01', 'is_active' => true,
    ]);
    // The open-ended 2024 row ends where the new one starts.
    FiscalRule::query()->whereNull('tenant_id')->where('country', 'CH')->where('code', 'standard')->whereDate('valid_from', '2024-01-01')->update(['valid_to' => '2030-12-31']);

    $catalog = new SwissVatRateCatalogService;

    expect($catalog->ratesForDate(CarbonImmutable::parse('2030-12-31'))['standard'])->toBe('8.10')
        ->and($catalog->ratesForDate(CarbonImmutable::parse('2031-01-01'))['standard'])->toBe('8.50');
});

test('the rate falls back to the built-in constants when the table has no row for the date', function (): void {
    FiscalRule::query()->whereNull('tenant_id')->where('country', 'CH')->forceDelete();

    expect((new SwissVatRateCatalogService)->ratesForDate(CarbonImmutable::parse('2025-06-01'))['standard'])->toBe('8.10');
});

test('the seeder is idempotent', function (): void {
    $count = FiscalRule::query()->count();

    (new FiscalRulesReferenceSeeder)->run();
    (new FiscalRulesReferenceSeeder)->run();

    expect($count)->toBeGreaterThan(20)->and(FiscalRule::query()->count())->toBe($count);
});

test('the factory resolves the engine of a country code and refuses an unknown one', function (): void {
    $factory = app(FiscalEngineFactory::class);

    expect($factory->for('ch'))->toBeInstanceOf(SwissFiscalEngine::class)
        ->and($factory->for('IT'))->toBeInstanceOf(ItalianFiscalEngine::class)
        ->and($factory->for('IT'))->toBeInstanceOf(FiscalEngineInterface::class)
        ->and($factory->countries())->toBe(['CH', 'IT'])
        ->and($factory->supports('DE'))->toBeFalse();

    $factory->for('DE');
})->throws(FiscalEngineException::class);

test('the Swiss engine delegates the rates to the VAT catalog by supply date', function (): void {
    $engine = app(FiscalEngineFactory::class)->for('CH');

    expect($engine->vatRates(CarbonImmutable::parse('2023-06-30'))['standard'])->toBe('7.70')
        ->and($engine->vatRates(CarbonImmutable::parse('2024-07-01'))['standard'])->toBe('8.10')
        ->and($engine->stampDuty('1000.00', CarbonImmutable::parse('2025-01-01'))['due'])->toBeFalse();
});

test('the Swiss engine withholds the 35 percent Verrechnungssteuer from the rule table', function (): void {
    $result = app(FiscalEngineFactory::class)->for('CH')->withholding('10000.00', 'verrechnungssteuer', CarbonImmutable::parse('2026-03-01'));

    expect($result)->toMatchArray(['rate' => '35.00', 'gross' => '10000.00', 'withheld' => '3500.00', 'net' => '6500.00']);
});

test('the Italian engine charges the bollo only above 77.47', function (): void {
    $engine = app(FiscalEngineFactory::class)->for('IT');
    $on = CarbonImmutable::parse('2026-03-01');

    expect($engine->stampDuty('77.47', $on))->toBe(['due' => false, 'amount' => '0.00', 'threshold' => '77.47'])
        ->and($engine->stampDuty('77.48', $on))->toBe(['due' => true, 'amount' => '2.00', 'threshold' => '77.47'])
        ->and($engine->vatRates($on)['standard'])->toBe('22.00');
});

test('a missing withholding rule is a business error', function (): void {
    app(FiscalEngineFactory::class)->for('IT')->withholding('100.00', 'unknown_code', CarbonImmutable::parse('2026-03-01'));
})->throws(FiscalEngineException::class);

test('the repository finds the rule period valid on a date and nothing before the first row', function (): void {
    $repository = app(FiscalRuleRepository::class);

    $global = $repository->find('CH', FiscalRule::TypeVatRate, 'standard', CarbonImmutable::parse('2020-05-05'));

    expect($global?->decimal(2))->toBe('7.70')
        ->and($repository->find('CH', FiscalRule::TypeVatRate, 'standard', CarbonImmutable::parse('2010-01-01')))->toBeNull();
});
