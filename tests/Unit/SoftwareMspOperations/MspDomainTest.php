<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\SoftwareMspOperations\Domain\Enums\AssetStatus;
use Modules\SoftwareMspOperations\Domain\Enums\FindingFlag;
use Modules\SoftwareMspOperations\Domain\Enums\MultiplierMode;
use Modules\SoftwareMspOperations\Domain\Enums\PenaltyType;
use Modules\SoftwareMspOperations\Domain\Enums\SlaPhase;
use Modules\SoftwareMspOperations\Domain\Enums\TargetOutcome;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Enums\TimeBand;
use Modules\SoftwareMspOperations\Domain\Enums\WarrantyState;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Services\BillingPeriods;
use Modules\SoftwareMspOperations\Domain\Services\DeductionCalculator;
use Modules\SoftwareMspOperations\Domain\Services\KpiCalculator;
use Modules\SoftwareMspOperations\Domain\Services\PenaltyCalculator;
use Modules\SoftwareMspOperations\Domain\Services\ProRataCalculator;
use Modules\SoftwareMspOperations\Domain\Services\ReconciliationEngine;
use Modules\SoftwareMspOperations\Domain\Services\SlaEvaluator;
use Modules\SoftwareMspOperations\Domain\Services\TimeBandClassifier;
use Modules\SoftwareMspOperations\Domain\Services\WallClockMeter;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Domain\ValueObjects\BusinessWindow;
use Modules\SoftwareMspOperations\Domain\ValueObjects\DeductionPolicy;
use Modules\SoftwareMspOperations\Domain\ValueObjects\SlaProgress;

function mspPolicy(int $increment = 15, int $grace = 5, MultiplierMode $mode = MultiplierMode::HIGHEST): DeductionPolicy
{
    return new DeductionPolicy($increment, $grace, ['business' => '1', 'after_hours' => '1.5', 'weekend' => '1.5', 'holiday' => '2'], ['P1' => '1.5', 'P2' => '1', 'P3' => '1', 'P4' => '1'], $mode);
}

function mspAt(string $time): CarbonImmutable
{
    return CarbonImmutable::parse('2027-01-18 '.$time, 'UTC');
}

test('decimal arithmetic rounds half away from zero and never goes through floats', function (): void {
    expect(Decimal::round('1.005', 2))->toBe('1.01')
        ->and(Decimal::round('2.345', 2))->toBe('2.35')
        ->and(Decimal::round('-2.345', 2))->toBe('-2.35')
        ->and(Decimal::add('0.1', '0.2', 2))->toBe('0.30')
        ->and(Decimal::abs('-3.5'))->toBe('3.5')
        ->and(Decimal::div('1', '0'))->toBe('0')
        ->and(Decimal::min('2', '3'))->toBe('2')
        ->and(Decimal::isNegative('-0.01'))->toBeTrue();
});

test('one hour of holiday on-call at 2.0x deducts two hours', function (): void {
    $result = (new DeductionCalculator)->calculate(60, mspPolicy(), TimeBand::HOLIDAY, TicketPriority::P3);

    expect($result->rawMinutes)->toBe(60)->and($result->roundedMinutes)->toBe(60)->and($result->multiplier)->toBe('2.00')->and($result->deductedHours)->toBe('2.0000');
});

test('a short call inside the grace period costs nothing and is flagged', function (): void {
    $result = (new DeductionCalculator)->calculate(4, mspPolicy(), TimeBand::BUSINESS, TicketPriority::P3);

    expect($result->graceApplied)->toBeTrue()->and($result->roundedMinutes)->toBe(0)->and($result->deductedHours)->toBe('0.0000');
});

test('the worked minutes round up to the billing increment', function (): void {
    $calculator = new DeductionCalculator;

    expect($calculator->calculate(16, mspPolicy(), TimeBand::BUSINESS, TicketPriority::P3)->roundedMinutes)->toBe(30)
        ->and($calculator->calculate(16, mspPolicy(), TimeBand::BUSINESS, TicketPriority::P3)->deductedHours)->toBe('0.5000')
        ->and($calculator->calculate(30, mspPolicy(30, 0), TimeBand::BUSINESS, TicketPriority::P3)->roundedMinutes)->toBe(30)
        ->and($calculator->calculate(31, mspPolicy(30, 0), TimeBand::BUSINESS, TicketPriority::P3)->roundedMinutes)->toBe(60)
        ->and($calculator->calculate(0, mspPolicy(), TimeBand::BUSINESS, TicketPriority::P3)->deductedHours)->toBe('0.0000');
});

test('an urgent ticket after hours takes the higher multiplier, or both when they stack', function (): void {
    $calculator = new DeductionCalculator;

    expect($calculator->calculate(60, mspPolicy(), TimeBand::AFTER_HOURS, TicketPriority::P1)->deductedHours)->toBe('1.5000')
        ->and($calculator->calculate(60, mspPolicy(15, 5, MultiplierMode::STACK), TimeBand::AFTER_HOURS, TicketPriority::P1)->deductedHours)->toBe('2.2500')
        ->and($calculator->calculate(60, mspPolicy(), TimeBand::BUSINESS, TicketPriority::P2)->multiplier)->toBe('1.00');
});

test('the ticket priority of the helpdesk maps onto P1 to P4', function (): void {
    expect(TicketPriority::fromTicket('critical'))->toBe(TicketPriority::P1)
        ->and(TicketPriority::fromTicket('urgent'))->toBe(TicketPriority::P1)
        ->and(TicketPriority::fromTicket('high'))->toBe(TicketPriority::P2)
        ->and(TicketPriority::fromTicket('medium'))->toBe(TicketPriority::P3)
        ->and(TicketPriority::fromTicket('low'))->toBe(TicketPriority::P4)
        ->and(TicketPriority::fromTicket(null))->toBe(TicketPriority::P4);
});

test('the time band follows holidays, weekends and the working window in the contract time zone', function (): void {
    $classifier = new TimeBandClassifier;
    $window = new BusinessWindow([1, 2, 3, 4, 5], '09:00', '18:00', 'Europe/Rome');

    // Monday 18 January 2027, Rome is UTC+1.
    expect($classifier->classify(mspAt('09:00'), $window))->toBe(TimeBand::BUSINESS)
        ->and($classifier->classify(mspAt('16:59'), $window))->toBe(TimeBand::BUSINESS)
        ->and($classifier->classify(mspAt('17:00'), $window))->toBe(TimeBand::AFTER_HOURS)
        ->and($classifier->classify(mspAt('07:59'), $window))->toBe(TimeBand::AFTER_HOURS)
        ->and($classifier->classify(CarbonImmutable::parse('2027-01-23 10:00:00', 'UTC'), $window))->toBe(TimeBand::WEEKEND)
        ->and($classifier->classify(CarbonImmutable::parse('2027-01-06 10:00:00', 'UTC'), $window, ['2027-01-06']))->toBe(TimeBand::HOLIDAY)
        ->and($classifier->classify(CarbonImmutable::parse('2027-01-24 10:00:00', 'UTC'), $window, ['2027-01-24' => true]))->toBe(TimeBand::HOLIDAY);
});

test('the pro rata of a mid-month upgrade counts the effective day and the days left over the days of the period', function (): void {
    $calculator = new ProRataCalculator;
    $start = CarbonImmutable::parse('2027-03-01');
    $end = CarbonImmutable::parse('2027-03-31');

    $upgrade = $calculator->calculate($start, $end, CarbonImmutable::parse('2027-03-16'), '5', '10');
    $downgrade = $calculator->calculate($start, $end, CarbonImmutable::parse('2027-03-16'), '-2', '10');
    $wholePeriod = $calculator->calculate($start, $end, $start, '5', '10');

    expect($upgrade->periodDays)->toBe(31)->and($upgrade->activeDays)->toBe(16)->and($upgrade->amount)->toBe('25.81')
        ->and($downgrade->amount)->toBe('-10.32')
        ->and($wholePeriod->amount)->toBe('50.00')->and($wholePeriod->ratio)->toBe('1.000000');
});

test('a change outside the billing period is refused', function (): void {
    expect(fn () => (new ProRataCalculator)->calculate(CarbonImmutable::parse('2027-03-01'), CarbonImmutable::parse('2027-03-31'), CarbonImmutable::parse('2027-04-02'), '1', '10'))
        ->toThrow(MspException::class);
});

test('billing periods repeat from the anchor and clamp the day at the month end', function (): void {
    $periods = new BillingPeriods;
    $anchor = CarbonImmutable::parse('2027-01-31');

    [$start, $end] = $periods->containing($anchor, 1, CarbonImmutable::parse('2027-02-15'));
    expect($start->toDateString())->toBe('2027-01-31')->and($end->toDateString())->toBe('2027-02-27');

    [$start, $end] = $periods->containing($anchor, 1, CarbonImmutable::parse('2027-02-28'));
    expect($start->toDateString())->toBe('2027-02-28')->and($end->toDateString())->toBe('2027-03-30');

    [$start, $end] = $periods->containing(CarbonImmutable::parse('2027-03-01'), 12, CarbonImmutable::parse('2028-02-29'));
    expect($start->toDateString())->toBe('2027-03-01')->and($end->toDateString())->toBe('2028-02-29')
        ->and($periods->nextStart(CarbonImmutable::parse('2027-03-01'), 12, CarbonImmutable::parse('2028-02-29'))->toDateString())->toBe('2028-03-01');
});

test('the first response target is met, warned or breached on the wall clock', function (): void {
    $evaluator = new SlaEvaluator;
    $meter = new WallClockMeter;
    $started = mspAt('10:00');

    $pending = $evaluator->evaluate(60, 240, 80, new SlaProgress($started), mspAt('10:30'), $meter);
    expect($pending->frtOutcome)->toBe(TargetOutcome::PENDING)->and($pending->frtWarning)->toBeFalse()->and($pending->frtRemainingMinutes())->toBe(30);

    $warning = $evaluator->evaluate(60, 240, 80, new SlaProgress($started), mspAt('10:50'), $meter);
    expect($warning->frtOutcome)->toBe(TargetOutcome::PENDING)->and($warning->frtWarning)->toBeTrue();

    $breached = $evaluator->evaluate(60, 240, 80, new SlaProgress($started), mspAt('11:30'), $meter);
    expect($breached->frtOutcome)->toBe(TargetOutcome::BREACHED)->and($breached->frtWarning)->toBeFalse();

    $met = $evaluator->evaluate(60, 240, 80, new SlaProgress($started, mspAt('10:40')), mspAt('13:00'), $meter);
    expect($met->frtOutcome)->toBe(TargetOutcome::MET)->and($met->frtElapsedMinutes)->toBe(40);
});

test('the time waiting for the customer does not count against the targets', function (): void {
    $evaluator = new SlaEvaluator;
    $meter = new WallClockMeter;
    $closedPause = new SlaProgress(mspAt('10:00'), null, null, [['from' => mspAt('10:20'), 'to' => mspAt('10:50')]]);

    $snapshot = $evaluator->evaluate(60, 240, 80, $closedPause, mspAt('11:30'), $meter);
    // 90 minutes since the start, 30 of them paused: exactly on the target, not breached.
    expect($snapshot->frtElapsedMinutes)->toBe(60)->and($snapshot->frtOutcome)->toBe(TargetOutcome::PENDING)->and($snapshot->phase)->toBe(SlaPhase::RUNNING);

    $openPause = new SlaProgress(mspAt('10:00'), null, null, [['from' => mspAt('10:30'), 'to' => null]]);
    $paused = $evaluator->evaluate(60, 240, 80, $openPause, mspAt('12:00'), $meter);
    expect($paused->phase)->toBe(SlaPhase::PAUSED)->and($paused->resolutionElapsedMinutes)->toBe(30)->and($paused->frtOutcome)->toBe(TargetOutcome::PENDING);

    $resolved = $evaluator->evaluate(60, 240, 80, new SlaProgress(mspAt('10:00'), mspAt('10:10'), mspAt('12:00')), mspAt('18:00'), $meter);
    expect($resolved->phase)->toBe(SlaPhase::COMPLETED)->and($resolved->resolutionOutcome)->toBe(TargetOutcome::MET)->and($resolved->resolutionElapsedMinutes)->toBe(120);
});

test('the service credit adds the penalty of every breach and stops at the cap', function (): void {
    $calculator = new PenaltyCalculator;
    $breaches = [
        ['type' => PenaltyType::PERCENT_OF_FEE, 'value' => '5'],
        ['type' => PenaltyType::PERCENT_OF_FEE, 'value' => '2'],
        ['type' => PenaltyType::FIXED, 'value' => '50'],
        ['type' => PenaltyType::NONE, 'value' => '99'],
    ];

    expect($calculator->calculate($breaches, '1000', null))->toBe(['gross' => '120.00', 'capped' => '120.00', 'cap' => null])
        ->and($calculator->calculate($breaches, '1000', '10'))->toBe(['gross' => '120.00', 'capped' => '100.00', 'cap' => '100.00'])
        ->and($calculator->calculate([], '1000', '10')['capped'])->toBe('0.00');
});

test('the reconciliation flags what is paid and not billed, over-billing and margin leaks', function (): void {
    $lines = [
        ['id' => 'l1', 'customer_id' => 'A', 'sku' => 'M365', 'quantity' => '10', 'unit_cost' => '6'],
        ['id' => 'l2', 'customer_id' => 'B', 'sku' => 'M365', 'quantity' => '5', 'unit_cost' => '6'],
        ['id' => 'l3', 'customer_id' => 'C', 'sku' => 'M365', 'quantity' => '8', 'unit_cost' => '6'],
        ['id' => 'l4', 'customer_id' => 'D', 'sku' => 'GWS', 'quantity' => '4', 'unit_cost' => '6'],
        ['id' => 'l5', 'customer_id' => 'E', 'sku' => 'BKP', 'quantity' => '10', 'unit_cost' => '9.5'],
        ['id' => 'l6', 'customer_id' => null, 'sku' => 'M365', 'quantity' => '2', 'unit_cost' => '6'],
    ];
    $subs = [
        ['id' => 's1', 'customer_id' => 'A', 'sku' => 'M365', 'quantity' => '10', 'unit_price' => '8', 'unit_cost' => '6'],
        ['id' => 's3', 'customer_id' => 'C', 'sku' => 'M365', 'quantity' => '5', 'unit_price' => '8', 'unit_cost' => '6'],
        ['id' => 's4', 'customer_id' => 'D', 'sku' => 'GWS', 'quantity' => '6', 'unit_price' => '8', 'unit_cost' => '6'],
        ['id' => 's5', 'customer_id' => 'E', 'sku' => 'BKP', 'quantity' => '10', 'unit_price' => '10', 'unit_cost' => '9.5'],
        ['id' => 's7', 'customer_id' => 'F', 'sku' => 'M365', 'quantity' => '3', 'unit_price' => '8', 'unit_cost' => '6'],
    ];

    $findings = (new ReconciliationEngine)->reconcile($lines, $subs, '10');
    $byLine = [];
    foreach ($findings as $finding) {
        $byLine[$finding->distributorLineId ?? 'none:'.$finding->customerId] = $finding;
    }

    expect($byLine['l1']->flag)->toBe(FindingFlag::MATCHED)->and($byLine['l1']->marginPercent)->toBe('25.00')
        ->and($byLine['l2']->flag)->toBe(FindingFlag::UNBILLED_CUSTOMER)->and($byLine['l2']->leakageAmount)->toBe('30.00')
        ->and($byLine['l3']->flag)->toBe(FindingFlag::UNBILLED_SEATS)->and($byLine['l3']->leakageAmount)->toBe('18.00')
        ->and($byLine['l4']->flag)->toBe(FindingFlag::OVER_BILLED)
        ->and($byLine['l5']->flag)->toBe(FindingFlag::MARGIN_LEAK)->and($byLine['l5']->leakageAmount)->toBe('5.56')
        ->and($byLine['l6']->flag)->toBe(FindingFlag::UNMAPPED)
        ->and($byLine['none:F']->flag)->toBe(FindingFlag::OVER_BILLED)->and($byLine['none:F']->distributorQuantity)->toBe('0');
});

test('the executive indicators follow their formulas', function (): void {
    $kpi = new KpiCalculator;
    $mrr = $kpi->mrr([['amount' => '120', 'months' => 1], ['amount' => '1200', 'months' => 12], ['amount' => '300', 'months' => 3]]);

    expect($mrr)->toBe('320.00')->and($kpi->arr($mrr))->toBe('3840.00')
        ->and($kpi->logoChurnPercent(50, 2))->toBe('4.00')->and($kpi->logoChurnPercent(0, 0))->toBe('0.00')
        ->and($kpi->netRevenueChurnPercent('1000', '50', '20', '100'))->toBe('-3.00')
        ->and($kpi->slaCompliancePercent(95, 100))->toBe('95.00')->and($kpi->slaCompliancePercent(0, 0))->toBe('100.00')
        ->and($kpi->burnRatePer30Days('15', 30))->toBe('15.00')
        ->and($kpi->daysToDepletion('60', '30.00'))->toBe(60)->and($kpi->daysToDepletion('60', '0.00'))->toBeNull();
});

test('the warranty state is none, valid, expiring or expired and the worse of two wins', function (): void {
    $today = CarbonImmutable::parse('2027-06-01');

    expect(WarrantyState::of(null, $today, 60))->toBe(WarrantyState::NONE)
        ->and(WarrantyState::of(CarbonImmutable::parse('2027-05-31'), $today, 60))->toBe(WarrantyState::EXPIRED)
        ->and(WarrantyState::of(CarbonImmutable::parse('2027-06-01'), $today, 60))->toBe(WarrantyState::EXPIRING)
        ->and(WarrantyState::of(CarbonImmutable::parse('2027-07-31'), $today, 60))->toBe(WarrantyState::EXPIRING)
        ->and(WarrantyState::of(CarbonImmutable::parse('2027-08-01'), $today, 60))->toBe(WarrantyState::VALID)
        ->and(WarrantyState::VALID->worst(WarrantyState::EXPIRED))->toBe(WarrantyState::EXPIRED)
        ->and(WarrantyState::NONE->worst(WarrantyState::VALID))->toBe(WarrantyState::VALID);
});

test('an asset moves through its life cycle and a retired one stays retired', function (): void {
    expect(AssetStatus::ACTIVE->canTransitionTo(AssetStatus::IN_REPAIR))->toBeTrue()
        ->and(AssetStatus::IN_REPAIR->canTransitionTo(AssetStatus::ACTIVE))->toBeTrue()
        ->and(AssetStatus::STORED->canTransitionTo(AssetStatus::IN_REPAIR))->toBeFalse()
        ->and(AssetStatus::RETIRED->canTransitionTo(AssetStatus::ACTIVE))->toBeFalse()
        ->and(AssetStatus::ACTIVE->canTransitionTo(AssetStatus::ACTIVE))->toBeFalse();
});
