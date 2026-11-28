<?php

declare(strict_types=1);

use Modules\EquineVertical\Domain\Enums\AdministrationRoute;
use Modules\EquineVertical\Domain\Enums\ComplianceStatus;
use Modules\EquineVertical\Domain\Enums\FarrierServiceType;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Domain\Enums\PpeStage;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\ComplianceCalculator;
use Modules\EquineVertical\Domain\Services\DpaGuard;
use Modules\EquineVertical\Domain\Services\ExpenseSplitter;
use Modules\EquineVertical\Domain\Services\FarrierCycleCalculator;
use Modules\EquineVertical\Domain\Services\FeiAntidopingCalculator;
use Modules\EquineVertical\Domain\Services\IdentifierValidator;
use Modules\EquineVertical\Domain\Services\OwnershipSharesPolicy;
use Modules\EquineVertical\Domain\Services\PpeProtocol;
use Modules\EquineVertical\Domain\Services\PregnancyCheckPlanner;
use Modules\EquineVertical\Domain\Services\SyndicateSplitCalculator;

function eqErrorCode(callable $callback): ?string
{
    try {
        $callback();
    } catch (EquineException $exception) {
        return $exception->errorCode();
    }

    return null;
}

// --- Identifiers ---------------------------------------------------------------------------------------------------------------------------

test('a UELN has 15 characters starting with the 3 digit country code and a microchip 15 digits', function (): void {
    $validator = new IdentifierValidator;

    expect($validator->isValidUeln('380A00123456789'))->toBeTrue()
        ->and($validator->isValidUeln('756B00987654321'))->toBeTrue()
        ->and($validator->isValidUeln('38A00123456789'))->toBeFalse()
        ->and($validator->isValidUeln('380a00123456789'))->toBeFalse()
        ->and($validator->isValidUeln('380A001234567890'))->toBeFalse()
        ->and($validator->isValidMicrochip('380260000123456'))->toBeTrue()
        ->and($validator->isValidMicrochip('38026000012345X'))->toBeFalse()
        ->and($validator->isValidMicrochip('3802600001234'))->toBeFalse();
});

// --- Syndicate shares ----------------------------------------------------------------------------------------------------------------------

test('the shares total 100.0000 percent exactly, in ten-thousandths', function (): void {
    $policy = new OwnershipSharesPolicy;

    expect(eqErrorCode(fn () => $policy->assertTotals100(['50', '30', '20'])))->toBeNull()
        ->and(eqErrorCode(fn () => $policy->assertTotals100(['33.3333', '33.3333', '33.3334'])))->toBeNull()
        ->and(eqErrorCode(fn () => $policy->assertTotals100(['33.3333', '33.3333', '33.3333'])))->toBe('shares_must_total_100')
        ->and(eqErrorCode(fn () => $policy->assertTotals100(['60', '30'])))->toBe('shares_must_total_100')
        ->and(eqErrorCode(fn () => $policy->assertTotals100(['110', '-10'])))->toBe('shares_must_total_100')
        ->and(eqErrorCode(fn () => $policy->assertTotals100([])))->toBe('shares_must_total_100')
        ->and($policy->toBasisUnits('33.3334'))->toBe(333334);
});

test('an amount is split pro rata with the largest remainder so the parts add up to the amount', function (): void {
    $splitter = new ExpenseSplitter;

    expect($splitter->allocate(10_000, ['a' => 500_000, 'b' => 300_000, 'c' => 200_000]))->toBe(['a' => 5_000, 'b' => 3_000, 'c' => 2_000])
        ->and(array_sum($splitter->allocate(10_001, ['a' => 333_333, 'b' => 333_333, 'c' => 333_334])))->toBe(10_001)
        ->and($splitter->allocate(1, ['a' => 500_000, 'b' => 500_000]))->toBe(['a' => 1, 'b' => 0])
        ->and($splitter->allocate(0, ['a' => 1, 'b' => 1]))->toBe(['a' => 0, 'b' => 0]);
    expect(fn () => $splitter->allocate(100, []))->toThrow(InvalidArgumentException::class);
});

test('the net amount and the VAT of every expense are split separately and add up per line and per owner', function (): void {
    $calculator = new SyndicateSplitCalculator(new ExpenseSplitter);
    $weights = ['a' => 500_000, 'b' => 300_000, 'c' => 200_000];

    $result = $calculator->split([
        ['id' => 'e1', 'net_cents' => 100_000, 'vat_rate' => 22.0],
        ['id' => 'e2', 'net_cents' => 3_333, 'vat_rate' => 22.0],
    ], $weights);

    foreach (['e1' => [100_000, 22_000], 'e2' => [3_333, 733]] as $expense => [$net, $vat]) {
        expect(array_sum(array_column($result['lines'][$expense], 'net_cents')))->toBe($net)
            ->and(array_sum(array_column($result['lines'][$expense], 'vat_cents')))->toBe($vat);
    }

    expect($result['owners']['a']['net_cents'])->toBe(51_666)
        ->and(array_sum(array_column($result['owners'], 'gross_cents')))->toBe(100_000 + 22_000 + 3_333 + 733);
});

// --- Food chain and antidoping -------------------------------------------------------------------------------------------------------------

test('a NON_DPA horse has no food restriction', function (): void {
    $guard = new DpaGuard;
    $at = new DateTimeImmutable('2027-01-18 09:00:00');

    $result = $guard->evaluate(FoodChainStatus::NON_DPA, ['banned_for_dpa' => true, 'essential_substance' => true, 'meat_withdrawal_days' => 30], $at);

    expect($result['allowed'])->toBeTrue()->and($result['requires_passport_endorsement'])->toBeFalse()->and($result['meat_withdrawal_until'])->toBeNull();
});

test('a DPA horse refuses a banned molecule, endorses an essential substance for 180 days and keeps the meat withdrawal of the others', function (): void {
    $guard = new DpaGuard;
    $at = new DateTimeImmutable('2027-01-18 09:00:00');

    $banned = $guard->evaluate(FoodChainStatus::DPA, ['banned_for_dpa' => true, 'essential_substance' => false, 'meat_withdrawal_days' => 0], $at);
    $essential = $guard->evaluate(FoodChainStatus::DPA, ['banned_for_dpa' => false, 'essential_substance' => true, 'meat_withdrawal_days' => 0], $at);
    $plain = $guard->evaluate(FoodChainStatus::DPA, ['banned_for_dpa' => false, 'essential_substance' => false, 'meat_withdrawal_days' => 5], $at);
    $none = $guard->evaluate(FoodChainStatus::DPA, ['banned_for_dpa' => false, 'essential_substance' => false, 'meat_withdrawal_days' => 0], $at);

    expect($banned['allowed'])->toBeFalse()->and($banned['blocked_reason_code'])->toBe('substance_banned_for_dpa')
        ->and($essential['requires_passport_endorsement'])->toBeTrue()
        ->and($essential['essential_withdrawal_days'])->toBe(180)
        ->and($essential['meat_withdrawal_until']?->format('Y-m-d'))->toBe('2027-07-17')
        ->and($plain['meat_withdrawal_until']?->format('Y-m-d'))->toBe('2027-01-23')
        ->and($none['meat_withdrawal_until'])->toBeNull();
});

test('the competition clearance is the longer of the detection time of the route and the withdrawal time', function (): void {
    $calculator = new FeiAntidopingCalculator;
    $at = new DateTimeImmutable('2027-01-18 09:00:00');
    $triamcinolone = ['detection_time_hours' => 168, 'ia_detection_time_hours' => 504, 'withdrawal_time_hours' => 168];
    $flunixin = ['detection_time_hours' => 48, 'ia_detection_time_hours' => null, 'withdrawal_time_hours' => 72];

    $ia = $calculator->calculate($triamcinolone, AdministrationRoute::INTRA_ARTICULAR, $at);
    $iv = $calculator->calculate($triamcinolone, AdministrationRoute::INTRAVENOUS, $at);
    $longerWithdrawal = $calculator->calculate($flunixin, AdministrationRoute::INTRAVENOUS, $at);
    $noIaTime = $calculator->calculate($flunixin, AdministrationRoute::INTRA_ARTICULAR, $at);

    expect($ia['detection_time_hours'])->toBe(504)
        ->and($ia['clearance_at']->format('Y-m-d H:i'))->toBe('2027-02-08 09:00')
        ->and($iv['clearance_at']->format('Y-m-d H:i'))->toBe('2027-01-25 09:00')
        ->and($longerWithdrawal['clearance_at']->format('Y-m-d H:i'))->toBe('2027-01-21 09:00')
        ->and($noIaTime['detection_time_hours'])->toBe(48);
});

test('every substance of the reference catalogue is consistent', function (): void {
    $codes = [];

    foreach ((array) config('equine_vertical.substances') as $substance) {
        $codes[] = $substance['code'];
        expect($substance['detection'])->toBeInt()->and($substance['withdrawal'])->toBeInt();

        if ($substance['ia'] !== null) {
            expect($substance['ia'])->toBeGreaterThanOrEqual($substance['detection']);
        }
    }

    expect($codes)->toHaveCount(count(array_unique($codes)));
});

// --- Deadlines -----------------------------------------------------------------------------------------------------------------------------

test('the FEI influenza deadline is 6 months plus the 7 day buffer after the last booster', function (): void {
    $calculator = new ComplianceCalculator;

    expect($calculator->nextFluDue(new DateTimeImmutable('2026-12-01'))->format('Y-m-d'))->toBe('2027-06-08')
        ->and($calculator->nextEhvDue(new DateTimeImmutable('2026-12-01'))->format('Y-m-d'))->toBe('2027-06-01')
        ->and($calculator->nextCogginsDue(new DateTimeImmutable('2026-12-01'))->format('Y-m-d'))->toBe('2027-12-01');
});

test('a deadline is overdue, due soon, compliant or missing', function (): void {
    $calculator = new ComplianceCalculator;
    $today = new DateTimeImmutable('2027-01-18 15:00:00');

    expect($calculator->status(null, $today)['status'])->toBe(ComplianceStatus::MISSING)
        ->and($calculator->status(new DateTimeImmutable('2027-01-17'), $today))->toBe(['status' => ComplianceStatus::OVERDUE, 'days_left' => -1])
        ->and($calculator->status(new DateTimeImmutable('2027-01-18'), $today)['status'])->toBe(ComplianceStatus::DUE_SOON)
        ->and($calculator->status(new DateTimeImmutable('2027-02-17'), $today)['status'])->toBe(ComplianceStatus::DUE_SOON)
        ->and($calculator->status(new DateTimeImmutable('2027-02-18'), $today)['status'])->toBe(ComplianceStatus::OK);
});

test('the farrier cycle adds the interval in weeks and each service has its default', function (): void {
    $calculator = new FarrierCycleCalculator;

    expect($calculator->nextDue(new DateTimeImmutable('2027-01-18'), 5)->format('Y-m-d'))->toBe('2027-02-22')
        ->and($calculator->defaultWeeks(FarrierServiceType::TRIMMING))->toBe(6)
        ->and($calculator->defaultWeeks(FarrierServiceType::FULL_4_SHOEING))->toBe(5);
});

test('the pregnancy checks fall 14, 28 and 45 days after the insemination', function (): void {
    $planner = new PregnancyCheckPlanner;
    $schedule = $planner->schedule(new DateTimeImmutable('2027-03-01 12:00:00'));

    expect(array_column($schedule, 'day'))->toBe([14, 28, 45])
        ->and(array_column($schedule, 'due_on'))->toBe(['2027-03-15', '2027-03-29', '2027-04-15'])
        ->and($schedule[0]['performed_on'])->toBeNull()
        ->and($planner->expectedFoaling(new DateTimeImmutable('2027-03-01'))->format('Y-m-d'))->toBe('2028-02-04');
});

// --- Pre-purchase examination --------------------------------------------------------------------------------------------------------------

test('the radiographic protocol has 24 core projections and at most 42 in all, with unique codes', function (): void {
    $protocol = new PpeProtocol;

    expect($protocol->coreProjectionCodes())->toHaveCount(24)
        ->and($protocol->projectionCodes())->toHaveCount(42)
        ->and($protocol->projectionCodes())->toBe(array_values(array_unique($protocol->projectionCodes())))
        ->and($protocol->projectionCodes())->toContain('FOOT_LF_DP')->toContain('SPINE_KISSING_CRANIAL');
});

test('each stage of the examination is complete only with its required content', function (): void {
    $protocol = new PpeProtocol;
    $flexion = array_map(static fn (string $limb): array => ['limb' => $limb, 'test' => 'DIGITAL', 'baseline_aaep' => 0, 'post_flexion_aaep' => 2], ['LF', 'RF', 'LH', 'RH']);
    $projections = array_map(static fn (string $code): array => ['code' => $code, 'done' => true], $protocol->coreProjectionCodes());

    expect($protocol->isComplete(PpeStage::STAGE_1_REST, ['cardiovascular' => 'ok', 'respiratory' => 'ok', 'ophthalmic' => 'ok', 'musculoskeletal' => 'ok']))->toBeTrue()
        ->and($protocol->isComplete(PpeStage::STAGE_1_REST, ['cardiovascular' => 'ok', 'respiratory' => '']))->toBeFalse()
        ->and($protocol->isComplete(PpeStage::STAGE_2_MOVEMENT, ['hard_ground' => ['trot' => 'sound'], 'soft_ground' => ['circles' => 'sound']]))->toBeTrue()
        ->and($protocol->isComplete(PpeStage::STAGE_2_MOVEMENT, ['hard_ground' => ['trot' => 'sound']]))->toBeFalse()
        ->and($protocol->isComplete(PpeStage::STAGE_3_FLEXION, ['tests' => $flexion]))->toBeTrue()
        ->and($protocol->isComplete(PpeStage::STAGE_3_FLEXION, ['tests' => array_slice($flexion, 0, 3)]))->toBeFalse()
        ->and($protocol->isComplete(PpeStage::STAGE_3_FLEXION, ['tests' => [['limb' => 'LF', 'test' => 'DIGITAL', 'baseline_aaep' => 0, 'post_flexion_aaep' => 9]] + $flexion]))->toBeFalse()
        ->and($protocol->isComplete(PpeStage::STAGE_4_EXERCISE, ['mode' => 'RIDDEN', 'respiratory_noise' => true, 'recovery_heart_rate_bpm' => 50]))->toBeTrue()
        ->and($protocol->isComplete(PpeStage::STAGE_4_EXERCISE, ['mode' => 'RIDDEN', 'recovery_heart_rate_bpm' => 50]))->toBeFalse()
        ->and($protocol->isComplete(PpeStage::STAGE_5_RADIOGRAPHY, ['projections' => $projections, 'endoscopy' => ['laryngeal_grade' => 'II']]))->toBeTrue()
        ->and($protocol->isComplete(PpeStage::STAGE_5_RADIOGRAPHY, ['projections' => $projections, 'endoscopy' => ['laryngeal_grade' => 'V']]))->toBeFalse()
        ->and($protocol->isComplete(PpeStage::STAGE_5_RADIOGRAPHY, ['projections' => array_slice($projections, 0, 23), 'endoscopy' => ['laryngeal_grade' => 'I']]))->toBeFalse();
});

test('the incomplete stages of an examination are listed in order', function (): void {
    $protocol = new PpeProtocol;

    expect($protocol->incompleteStages([]))->toBe(PpeStage::values())
        ->and($protocol->incompleteStages(['stage_1_rest' => ['cardiovascular' => 'a', 'respiratory' => 'a', 'ophthalmic' => 'a', 'musculoskeletal' => 'a']]))->toBe(array_slice(PpeStage::values(), 1));
});
