<?php

declare(strict_types=1);

use App\Exceptions\BusinessRuleException;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingNumberingService;
use Tests\Support\SelfBillingFixtures;

beforeEach(function (): void {
    $this->tenant = SelfBillingFixtures::tenant();
    app(TenantContext::class)->setTenant($this->tenant);
    $this->supplier = SelfBillingFixtures::supplier($this->tenant);
    $this->numbering = new SelfBillingNumberingService;
});

afterEach(fn () => app(TenantContext::class)->clear());

test('numbers are progressive inside the series of the agreement', function (): void {
    $agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['series_prefix' => 'AF']);

    $first = $this->numbering->reserve($agreement, CarbonImmutable::parse('2028-03-01'));
    $second = $this->numbering->reserve($agreement->refresh(), CarbonImmutable::parse('2028-03-02'));
    $third = $this->numbering->reserve($agreement->refresh(), CarbonImmutable::parse('2028-12-31'));

    expect($first)->toBe(['number' => 'AF2028/0001', 'year' => 2028, 'sequence' => 1])
        ->and($second['number'])->toBe('AF2028/0002')
        ->and($third['number'])->toBe('AF2028/0003')
        ->and($agreement->refresh()->series_next_number)->toBe(4);
});

test('with a yearly reset the first document of a new year restarts at 1; a document of an earlier year is refused', function (): void {
    $agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['series_prefix' => 'AR', 'series_next_number' => 41, 'series_year' => 2028]);

    expect($this->numbering->reserve($agreement, CarbonImmutable::parse('2028-06-01'))['number'])->toBe('AR2028/0041')
        ->and($this->numbering->reserve($agreement->refresh(), CarbonImmutable::parse('2029-01-02')))->toBe(['number' => 'AR2029/0001', 'year' => 2029, 'sequence' => 1]);

    $this->numbering->reserve($agreement->refresh(), CarbonImmutable::parse('2028-12-31'));
})->throws(BusinessRuleException::class);

test('without a yearly reset the sequence goes on across years', function (): void {
    $agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['series_prefix' => 'CN', 'series_yearly_reset' => false, 'series_next_number' => 7, 'series_year' => 2028]);

    expect($this->numbering->reserve($agreement, CarbonImmutable::parse('2028-11-01'))['number'])->toBe('CN/0007')
        ->and($this->numbering->reserve($agreement->refresh(), CarbonImmutable::parse('2029-02-01'))['number'])->toBe('CN/0008');
});

test('a number that was the last one handed out goes back to the series; an earlier one stays used', function (): void {
    $agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['series_prefix' => 'RL']);
    $a = $this->numbering->reserve($agreement, CarbonImmutable::parse('2028-03-01'));
    $b = $this->numbering->reserve($agreement->refresh(), CarbonImmutable::parse('2028-03-02'));

    $runA = new SelfBillingRun(['agreement_id' => $agreement->id, 'sequence_year' => $a['year'], 'sequence_number' => $a['sequence']]);
    $runB = new SelfBillingRun(['agreement_id' => $agreement->id, 'sequence_year' => $b['year'], 'sequence_number' => $b['sequence']]);

    expect($this->numbering->release($runA))->toBeFalse()
        ->and($this->numbering->release($runB))->toBeTrue()
        ->and($agreement->refresh()->series_next_number)->toBe(2)
        ->and($this->numbering->reserve($agreement, CarbonImmutable::parse('2028-03-03'))['number'])->toBe('RL2028/0002');
});

test('a number longer than SDI accepts is refused instead of being truncated', function (): void {
    expect(SelfBillingNumberingService::MaxLength)->toBe(20);

    $agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['series_prefix' => 'ABCDEFGH', 'series_padding' => 6, 'series_next_number' => 12345678, 'series_year' => 2028]);

    $this->numbering->reserve($agreement, CarbonImmutable::parse('2028-03-01'));
})->throws(BusinessRuleException::class);

test('two reservations from the same stale copy of the agreement never share a number', function (): void {
    $agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['series_prefix' => 'RC']);

    // The counter is read again under the lock, so a stale copy cannot hand out the same number twice.
    $numbers = [
        $this->numbering->reserve($agreement, CarbonImmutable::parse('2028-03-01'))['number'],
        $this->numbering->reserve($agreement, CarbonImmutable::parse('2028-03-01'))['number'],
    ];

    expect($numbers)->toBe(['RC2028/0001', 'RC2028/0002']);
});
