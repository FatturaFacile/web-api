<?php

declare(strict_types=1);

use Modules\GrantsInnovation\Domain\Enums\GseStatus;
use Modules\GrantsInnovation\Domain\Enums\Light;
use Modules\GrantsInnovation\Domain\Enums\ProjectType;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Domain\Services\F24QuotaPlanner;
use Modules\GrantsInnovation\Domain\Services\Oic16Calculator;
use Modules\GrantsInnovation\Domain\Services\PillarEvaluator;
use Modules\GrantsInnovation\Domain\Services\RdHourlyCost;
use Modules\GrantsInnovation\Domain\Services\SignatureHasher;

test('the hourly cost is gross plus contributions plus TFR plus the extra month accruals over the worked hours', function (): void {
    $cost = (new RdHourlyCost)->hourlyCost(3000.0, 900.0, null, null, 160.0);

    // TFR 3000 / 13.5 = 222.22, 13th month 3000 / 12 = 250
    expect($cost['tfr_accrual'])->toBe(222.22)
        ->and($cost['extra_month_accruals'])->toBe(250.0)
        ->and($cost['total_cost'])->toBe(4372.22)
        ->and($cost['hourly_cost'])->toBe(27.3264)
        ->and($cost['worked_hours'])->toBe(160.0);
});

test('the accruals can be given instead of derived, and 14 months accrue twice', function (): void {
    $calculator = new RdHourlyCost;

    $given = $calculator->hourlyCost(3000.0, 900.0, 200.0, 500.0, 160.0);
    $fourteen = $calculator->hourlyCost(3000.0, 900.0, null, null, 160.0, 2);

    expect($given['total_cost'])->toBe(4600.0)->and($given['hourly_cost'])->toBe(28.75)
        ->and($fourteen['extra_month_accruals'])->toBe(500.0)
        ->and($calculator->hourlyCost(3000.0, 900.0, null, null, 160.0, 0)['extra_month_accruals'])->toBe(0.0);
});

test('without worked hours there is no hourly cost', function (): void {
    expect(fn () => (new RdHourlyCost)->hourlyCost(3000.0, 900.0, null, null, 0.0))->toThrow(GrantsDomainException::class);
});

test('the Innosuisse cap limits the applied rate and the eligible cost follows it', function (): void {
    $calculator = new RdHourlyCost;

    expect($calculator->appliedRate(128.0, 110.0))->toBe(110.0)
        ->and($calculator->appliedRate(95.5, 110.0))->toBe(95.5)
        ->and($calculator->appliedRate(128.0, null))->toBe(128.0)
        ->and($calculator->eligibleCost(80.0, 110.0))->toBe(8800.0)
        ->and($calculator->eligibleCost(7.5, 95.5))->toBe(716.25);
});

test('the hours of all the projects can reach the worked hours but never exceed them', function (): void {
    $calculator = new RdHourlyCost;

    // 100 already booked + 60 = 160 worked: allowed
    $calculator->assertWithinAttendance(100.0, 60.0, 160.0);
    expect($calculator->remainingHours(100.0, 160.0))->toBe(60.0);

    try {
        $calculator->assertWithinAttendance(100.0, 60.5, 160.0);
        $this->fail('The booking beyond the attendance must be refused.');
    } catch (GrantsDomainException $exception) {
        expect($exception->errorCode())->toBe('double_dipping_exceeded')
            ->and($exception->context())->toBe(['logged' => 100.0, 'requested' => 60.5, 'worked' => 160.0, 'remaining' => 60.0]);
    }

    expect(fn () => $calculator->assertWithinAttendance(0.0, 1.0, 0.0))->toThrow(GrantsDomainException::class);
});

test('the signature hash changes when a signed figure, the role, the signer or the time changes', function (): void {
    $hasher = new SignatureHasher;
    $figures = ['hours' => '80.00', 'rate' => '110.0000', 'employee' => 'e1'];
    $hash = $hasher->hash($figures, 'researcher', 'u1', '2026-03-31T10:00:00+00:00');

    expect($hash)->toHaveLength(64)
        ->and($hasher->hash(array_reverse($figures, true), 'researcher', 'u1', '2026-03-31T10:00:00+00:00'))->toBe($hash)
        ->and($hasher->verify($hash, $figures, 'researcher', 'u1', '2026-03-31T10:00:00+00:00'))->toBeTrue()
        ->and($hasher->verify($hash, ['hours' => '81.00'] + $figures, 'researcher', 'u1', '2026-03-31T10:00:00+00:00'))->toBeFalse()
        ->and($hasher->verify($hash, $figures, 'pm', 'u1', '2026-03-31T10:00:00+00:00'))->toBeFalse()
        ->and($hasher->verify($hash, $figures, 'researcher', 'u2', '2026-03-31T10:00:00+00:00'))->toBeFalse()
        ->and($hasher->verify($hash, $figures, 'researcher', 'u1', '2026-03-31T10:00:01+00:00'))->toBeFalse();
});

test('the OIC 16 deferred income is released in proportion to the depreciation and closes at zero', function (): void {
    $rows = (new Oic16Calculator)->schedule(100000.0, 500000.0, [2027 => 100000.0, 2028 => 150000.0, 2029 => 150000.0, 2030 => 100000.0]);

    expect(array_column($rows, 'grant_revenue_recognized_amount'))->toBe([20000.0, 30000.0, 30000.0, 20000.0])
        ->and(array_column($rows, 'remaining_deferred_income_balance'))->toBe([80000.0, 50000.0, 20000.0, 0.0])
        ->and(array_column($rows, 'asset_depreciation_rate_pct'))->toBe([20.0, 30.0, 30.0, 20.0])
        ->and(array_column($rows, 'fiscal_year'))->toBe([2027, 2028, 2029, 2030]);
});

test('the rounding residue of the deferred income goes to the last year of a complete plan', function (): void {
    $rows = (new Oic16Calculator)->schedule(100.0, 300.0, [2027 => 100.0, 2028 => 100.0, 2029 => 100.0]);

    expect(round(array_sum(array_column($rows, 'grant_revenue_recognized_amount')), 2))->toBe(100.0)
        ->and($rows[2]['remaining_deferred_income_balance'])->toBe(0.0)
        ->and($rows[2]['grant_revenue_recognized_amount'])->toBe(33.34);
});

test('a partial plan keeps the balance and the years are sorted', function (): void {
    $rows = (new Oic16Calculator)->schedule(100000.0, 500000.0, [2028 => 100000.0, 2027 => 100000.0]);

    expect(array_column($rows, 'fiscal_year'))->toBe([2027, 2028])
        ->and($rows[1]['remaining_deferred_income_balance'])->toBe(60000.0)
        ->and((new Oic16Calculator)->schedule(1000.0, 0.0, [2027 => 10.0])[0]['grant_revenue_recognized_amount'])->toBe(0.0);
});

test('the credit is split in equal annual quotas with the residue on the last one', function (): void {
    $planner = new F24QuotaPlanner;

    $five = $planner->split(350000.0, 5, 2027);
    $three = $planner->split(100.0, 3, 2027);

    expect(array_column($five, 'amount'))->toBe([70000.0, 70000.0, 70000.0, 70000.0, 70000.0])
        ->and(array_column($five, 'installment_year'))->toBe([2027, 2028, 2029, 2030, 2031])
        ->and(array_column($three, 'amount'))->toBe([33.33, 33.33, 33.34])
        ->and(round(array_sum(array_column($three, 'amount')), 2))->toBe(100.0)
        ->and(fn () => $planner->split(100.0, 0, 2027))->toThrow(GrantsDomainException::class);
});

test('the F24 quotas unlock only with the interconnection, the ex-post and the auditor together', function (): void {
    $planner = new F24QuotaPlanner;

    expect($planner->unlocked(true, GseStatus::Submitted, true))->toBeTrue()
        ->and($planner->unlocked(true, GseStatus::Accepted, true))->toBeTrue()
        ->and($planner->unlocked(false, GseStatus::Accepted, true))->toBeFalse()
        ->and($planner->unlocked(true, GseStatus::NotSubmitted, true))->toBeFalse()
        ->and($planner->unlocked(true, GseStatus::Rejected, true))->toBeFalse()
        ->and($planner->unlocked(true, GseStatus::Accepted, false))->toBeFalse();
});

test('the five pillars get their light and reason from the facts', function (): void {
    $facts = [
        'orders_total' => 2, 'orders_annotated' => 2, 'invoices_total' => 3, 'invoices_open' => 0, 'has_asset' => true, 'interconnection_verified' => true,
        'iot_linked' => true, 'ex_post_submitted' => true, 'auditor_certified' => true, 'quotas_total' => 5, 'quotas_unlocked' => 5, 'deferred_rows' => 5,
    ];
    $evaluator = new PillarEvaluator;

    $green = $evaluator->evaluate($facts);
    expect(array_column($green, 'light'))->toBe(['green', 'green', 'green', 'green', 'green'])
        ->and(array_keys($green))->toBe(['order', 'invoices', 'delivery', 'appraisal', 'f24_oic16'])
        ->and($evaluator->overall($green))->toBe(Light::Green);

    $mixed = $evaluator->evaluate(array_merge($facts, [
        'orders_annotated' => 1, 'invoices_open' => 2, 'iot_linked' => false, 'auditor_certified' => false, 'quotas_unlocked' => 0,
    ]));
    expect($mixed['order'])->toBe(['light' => 'amber', 'reason' => 'orders_not_annotated'])
        ->and($mixed['invoices'])->toBe(['light' => 'red', 'reason' => 'invoice_anomalies'])
        ->and($mixed['delivery'])->toBe(['light' => 'amber', 'reason' => 'iot_missing'])
        ->and($mixed['appraisal'])->toBe(['light' => 'amber', 'reason' => 'appraisal_partial'])
        ->and($mixed['f24_oic16'])->toBe(['light' => 'amber', 'reason' => 'quotas_locked'])
        ->and($evaluator->overall($mixed))->toBe(Light::Red);
});

test('an empty dossier is red on every pillar except the invoices that wait for a first check', function (): void {
    $pillars = (new PillarEvaluator)->evaluate([
        'orders_total' => 0, 'orders_annotated' => 0, 'invoices_total' => 0, 'invoices_open' => 0, 'has_asset' => false, 'interconnection_verified' => false,
        'iot_linked' => false, 'ex_post_submitted' => false, 'auditor_certified' => false, 'quotas_total' => 0, 'quotas_unlocked' => 0, 'deferred_rows' => 0,
    ]);

    expect($pillars['order']['reason'])->toBe('no_orders')
        ->and($pillars['invoices'])->toBe(['light' => 'amber', 'reason' => 'no_invoices_checked'])
        ->and($pillars['delivery']['reason'])->toBe('no_asset')
        ->and($pillars['appraisal']['reason'])->toBe('appraisal_missing')
        ->and($pillars['f24_oic16']['reason'])->toBe('not_synchronised');
});

test('the delivery pillar asks for the interconnection before the IoT device', function (): void {
    $facts = [
        'orders_total' => 1, 'orders_annotated' => 1, 'invoices_total' => 1, 'invoices_open' => 0, 'has_asset' => true, 'interconnection_verified' => false,
        'iot_linked' => true, 'ex_post_submitted' => false, 'auditor_certified' => false, 'quotas_total' => 1, 'quotas_unlocked' => 0, 'deferred_rows' => 1,
    ];

    expect((new PillarEvaluator)->evaluate($facts)['delivery']['reason'])->toBe('not_interconnected');
});

test('the project types know their CUP, F24 code and quotas', function (): void {
    expect(ProjectType::Transition50It->requiresCup())->toBeTrue()
        ->and(ProjectType::Industria40It->requiresCup())->toBeTrue()
        ->and(ProjectType::RegionalGrantCup->requiresCup())->toBeTrue()
        ->and(ProjectType::RdTaxCreditIt->requiresCup())->toBeFalse()
        ->and(ProjectType::InnosuisseCh->requiresCup())->toBeFalse()
        ->and(ProjectType::InnosuisseCh->isSwiss())->toBeTrue()
        ->and(ProjectType::SefriHorizonCh->isSwiss())->toBeTrue()
        ->and(ProjectType::Transition50It->isSwiss())->toBeFalse()
        ->and(ProjectType::Transition50It->f24TaxCode())->toBe('7072')
        ->and(ProjectType::Industria40It->f24TaxCode())->toBe('6936')
        ->and(ProjectType::RdTaxCreditIt->f24TaxCode())->toBe('6938')
        ->and(ProjectType::InnosuisseCh->f24TaxCode())->toBeNull()
        ->and(ProjectType::Transition50It->defaultInstallments())->toBe(5)
        ->and(ProjectType::RdTaxCreditIt->defaultInstallments())->toBe(3);
});

test('the domain error carries a stable code, its context and an HTTP status', function (): void {
    $error = GrantsDomainException::because('close_blocked_invoice_anomalies', ['count' => 2], 409);

    expect($error->errorCode())->toBe('close_blocked_invoice_anomalies')
        ->and($error->context())->toBe(['count' => 2])
        ->and($error->getMessage())->toBe('close_blocked_invoice_anomalies');
});
