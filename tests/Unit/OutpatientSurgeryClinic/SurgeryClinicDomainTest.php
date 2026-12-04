<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistPhase;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\FeeSplitCalculator;
use Modules\OutpatientSurgeryClinic\Domain\Services\MultiPayerSplitter;
use Modules\OutpatientSurgeryClinic\Domain\Services\ProcedureStateMachine;
use Modules\OutpatientSurgeryClinic\Domain\Services\ScheduleCalculator;
use Modules\OutpatientSurgeryClinic\Domain\Services\UdiParser;

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Schedule: preparation, surgery, turnover and sanitisation intervals, half open conflicts
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

test('the timeline adds the preparation before and the turnover and sanitisation after the surgery, and the recovery stay on the bed', function (): void {
    $timeline = (new ScheduleCalculator)->timeline(CarbonImmutable::parse('2027-03-01 09:00:00'), 15, 60, 15, 20, 90);

    expect($timeline['prep_start_at']->format('H:i'))->toBe('08:45')
        ->and($timeline['surgery_start_at']->format('H:i'))->toBe('09:00')
        ->and($timeline['surgery_end_at']->format('H:i'))->toBe('10:00')
        ->and($timeline['blocked_until_at']->format('H:i'))->toBe('10:35')
        ->and($timeline['recovery_start_at']?->format('H:i'))->toBe('10:00')
        ->and($timeline['recovery_end_at']?->format('H:i'))->toBe('11:30');
});

test('a booking without a recovery stay has no bed interval', function (): void {
    $timeline = (new ScheduleCalculator)->timeline(CarbonImmutable::parse('2027-03-01 09:00:00'), 10, 30, 10, 10, 0);

    expect($timeline['recovery_start_at'])->toBeNull()->and($timeline['recovery_end_at'])->toBeNull();
});

test('intervals that touch do not overlap and intervals that cross do', function (): void {
    $calculator = new ScheduleCalculator;
    $at = static fn (string $time): CarbonImmutable => CarbonImmutable::parse('2027-03-01 '.$time);

    expect($calculator->overlaps($at('08:00'), $at('09:00'), $at('09:00'), $at('10:00')))->toBeFalse()
        ->and($calculator->overlaps($at('08:00'), $at('09:01'), $at('09:00'), $at('10:00')))->toBeTrue()
        ->and($calculator->overlaps($at('08:00'), $at('12:00'), $at('09:00'), $at('10:00')))->toBeTrue();
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// WHO checklist gated state machine
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

test('the incision needs the Sign-In and the Time-Out and the closure needs the Sign-Out and the reconciled counts', function (): void {
    $machine = new ProcedureStateMachine;
    $assert = static fn (callable $call): ?string => (static function () use ($call): ?string {
        try {
            $call();
        } catch (ClinicException $exception) {
            return $exception->errorCode();
        }

        return null;
    })();

    expect($assert(fn () => $machine->assertTransition(ProcedureStatus::TIMED_OUT, ProcedureStatus::IN_SURGERY, ['sign_in' => true, 'time_out' => true])))->toBeNull()
        ->and($assert(fn () => $machine->assertTransition(ProcedureStatus::TIMED_OUT, ProcedureStatus::IN_SURGERY, ['sign_in' => true])))->toBe('time_out_required')
        ->and($assert(fn () => $machine->assertTransition(ProcedureStatus::TIMED_OUT, ProcedureStatus::IN_SURGERY, ['time_out' => true])))->toBe('sign_in_required')
        ->and($assert(fn () => $machine->assertTransition(ProcedureStatus::SIGNED_OUT, ProcedureStatus::COMPLETED, [], true)))->toBe('sign_out_required')
        ->and($assert(fn () => $machine->assertTransition(ProcedureStatus::SIGNED_OUT, ProcedureStatus::COMPLETED, ['sign_out' => true], false)))->toBe('counts_not_reconciled')
        ->and($assert(fn () => $machine->assertTransition(ProcedureStatus::SIGNED_OUT, ProcedureStatus::COMPLETED, ['sign_out' => true], true)))->toBeNull();
});

test('the states cannot be skipped and a started procedure cannot be cancelled', function (): void {
    $machine = new ProcedureStateMachine;

    expect($machine->canTransition(ProcedureStatus::SCHEDULED, ProcedureStatus::IN_SURGERY))->toBeFalse()
        ->and($machine->canTransition(ProcedureStatus::SIGNED_IN, ProcedureStatus::IN_SURGERY))->toBeFalse()
        ->and($machine->canTransition(ProcedureStatus::TIMED_OUT, ProcedureStatus::CANCELLED))->toBeFalse()
        ->and($machine->canTransition(ProcedureStatus::IN_SURGERY, ProcedureStatus::CANCELLED))->toBeFalse()
        ->and($machine->canTransition(ProcedureStatus::COMPLETED, ProcedureStatus::SCHEDULED))->toBeFalse()
        ->and($machine->canTransition(ProcedureStatus::CHECKED_IN, ProcedureStatus::CANCELLED))->toBeTrue();
});

test('every checklist phase moves the procedure from the state before it to the state after it', function (): void {
    $machine = new ProcedureStateMachine;

    foreach (ChecklistPhase::cases() as $phase) {
        $before = $machine->statusBeforePhase($phase);
        $after = $machine->statusAfterPhase($phase);

        // The Time-Out is followed by the incision, the others by their own phase state.
        expect($before)->not->toBe($after);
    }

    expect($machine->statusAfterPhase(ChecklistPhase::SIGN_IN))->toBe(ProcedureStatus::SIGNED_IN)
        ->and($machine->statusBeforePhase(ChecklistPhase::TIME_OUT))->toBe(ProcedureStatus::SIGNED_IN)
        ->and($machine->statusBeforePhase(ChecklistPhase::SIGN_OUT))->toBe(ProcedureStatus::IN_SURGERY);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// UDI barcode (GS1)
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

test('a bracketed GS1 barcode is parsed into GTIN, expiry, lot and serial', function (): void {
    $udi = (new UdiParser)->parse('(01)07612345000121(17)301231(10)LOT2026A(21)SN0042');

    expect($udi)->toBe(['gtin' => '07612345000121', 'lot' => 'LOT2026A', 'serial' => 'SN0042', 'expiry' => '2030-12-31', 'production_date' => null]);
});

test('a raw scanner barcode with the group separator is parsed, and a day 00 expiry is the last day of the month', function (): void {
    $udi = (new UdiParser)->parse('0107612345000121'.'17300200'.'10LOT77'."\x1D".'21SER9');

    expect($udi['gtin'])->toBe('07612345000121')
        ->and($udi['expiry'])->toBe('2030-02-28')
        ->and($udi['lot'])->toBe('LOT77')
        ->and($udi['serial'])->toBe('SER9');
});

test('a barcode with a wrong check digit, a wrong format or a wrong date is refused', function (): void {
    $parser = new UdiParser;
    $code = static function (callable $call): string {
        try {
            $call();
        } catch (ClinicException $exception) {
            return $exception->errorCode();
        }

        return 'accepted';
    };

    expect($code(fn () => $parser->parse('(01)07612345000122(10)A')))->toBe('udi_gtin_checksum')
        ->and($code(fn () => $parser->parse('hello')))->toBe('udi_invalid')
        ->and($code(fn () => $parser->parse('')))->toBe('udi_invalid')
        ->and($code(fn () => $parser->parse('(01)07612345000121(17)301331(10)A')))->toBe('udi_invalid')
        ->and($parser->validGtin('07612345000121'))->toBeTrue()
        ->and($parser->validGtin('07612345000120'))->toBeFalse();
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Fee splitting
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

test('the doctor shares are percentages of the base without the room rental and the materials, and the clinic keeps the remainder', function (): void {
    $shares = (new FeeSplitCalculator)->split(100000, 20000, 10000, [
        ['role' => 'lead_surgeon', 'rule_type' => 'percentage', 'rule_value' => 60.0, 'deduct_room_rental' => true, 'deduct_materials' => true],
        ['role' => 'anesthesiologist', 'rule_type' => 'percentage', 'rule_value' => 15.0, 'deduct_room_rental' => true, 'deduct_materials' => true],
    ]);

    $byRole = array_column($shares, 'accrued_cents', 'role');

    // The base of a doctor is 100000 - 20000 - 10000 = 70000.
    expect($byRole['lead_surgeon'])->toBe(42000)
        ->and($byRole['anesthesiologist'])->toBe(10500)
        ->and($byRole['clinic'])->toBe(100000 - 42000 - 10500)
        ->and(array_sum($byRole))->toBe(100000)
        ->and($shares[0]['room_rental_deduction_cents'])->toBe(20000)
        ->and($shares[0]['materials_deduction_cents'])->toBe(10000);
});

test('a rule that does not deduct works on the whole amount and a fixed tariff is paid as it is, capped at the base', function (): void {
    $shares = (new FeeSplitCalculator)->split(80000, 30000, 0, [
        ['role' => 'lead_surgeon', 'rule_type' => 'percentage', 'rule_value' => 50.0, 'deduct_room_rental' => false, 'deduct_materials' => true],
        ['role' => 'assistant_surgeon', 'rule_type' => 'fixed', 'rule_value' => 300.0, 'deduct_room_rental' => true, 'deduct_materials' => true],
    ]);

    $byRole = array_column($shares, 'accrued_cents', 'role');

    expect($byRole['lead_surgeon'])->toBe(40000)
        ->and($byRole['assistant_surgeon'])->toBe(30000)
        ->and($byRole['clinic'])->toBe(10000);

    // A fixed tariff above the base of the doctor is capped at the base (80000 - 30000 of room rental).
    $capped = (new FeeSplitCalculator)->split(80000, 30000, 0, [
        ['role' => 'anesthesiologist', 'rule_type' => 'fixed', 'rule_value' => 9999.0, 'deduct_room_rental' => true, 'deduct_materials' => true],
    ]);

    expect(array_column($capped, 'accrued_cents', 'role')['anesthesiologist'])->toBe(50000);
});

test('the shares of the doctors cannot exceed the billed amount', function (): void {
    (new FeeSplitCalculator)->split(10000, 0, 0, [
        ['role' => 'lead_surgeon', 'rule_type' => 'percentage', 'rule_value' => 70.0, 'deduct_room_rental' => false, 'deduct_materials' => false],
        ['role' => 'anesthesiologist', 'rule_type' => 'percentage', 'rule_value' => 50.0, 'deduct_room_rental' => false, 'deduct_materials' => false],
    ]);
})->throws(ClinicException::class);

test('a share is payable only for the fraction of the invoice that was collected', function (): void {
    $calculator = new FeeSplitCalculator;

    // 42000 accrued on an invoice of 100000 of which 25000 was paid: 10500 backed by cash.
    expect($calculator->collectedCents(42000, 100000, 25000))->toBe(10500)
        ->and($calculator->collectedCents(42000, 100000, 0))->toBe(0)
        ->and($calculator->collectedCents(42000, 100000, 150000))->toBe(42000)
        ->and($calculator->collectedCents(42000, 0, 100))->toBe(0)
        ->and($calculator->liquidatableCents(10500, 4000))->toBe(6500)
        ->and($calculator->liquidatableCents(1000, 4000))->toBe(0);
});

test('the reconciliation status follows the cash and the payouts', function (): void {
    $calculator = new FeeSplitCalculator;

    expect($calculator->status(42000, 0, 0))->toBe(FeeStatus::ACCRUED)
        ->and($calculator->status(42000, 10500, 0))->toBe(FeeStatus::PARTIALLY_COLLECTED)
        ->and($calculator->status(42000, 42000, 0))->toBe(FeeStatus::LIQUIDATABLE)
        ->and($calculator->status(42000, 42000, 42000))->toBe(FeeStatus::SETTLED);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Multi-payer split
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

test('LAMal pays after the deductible and the co-pay and the supplementary LCA covers what is left', function (): void {
    $result = (new MultiPayerSplitter)->split(500000, [
        ['payer_type' => 'lamal', 'payer_name' => 'LAMal', 'coverage_percent' => 100.0, 'deductible_remaining' => 300.0, 'copay_percent' => 10.0, 'ceiling_remaining' => null],
        ['payer_type' => 'lca', 'payer_name' => 'LCA', 'coverage_percent' => 100.0, 'deductible_remaining' => 0.0, 'copay_percent' => 0.0, 'ceiling_remaining' => 15000.0],
    ]);

    // 5000.00 - 300.00 deductible = 4700.00; 10% co-pay = 470.00; LAMal pays 4230.00; the patient part 770.00 is covered by the LCA.
    expect($result['claims'][0]['covered_cents'])->toBe(423000)
        ->and($result['claims'][0]['deductible_cents'])->toBe(30000)
        ->and($result['claims'][0]['copay_cents'])->toBe(47000)
        ->and($result['claims'][0]['patient_cents'])->toBe(77000)
        ->and($result['claims'][1]['covered_cents'])->toBe(77000)
        ->and($result['patient_cents'])->toBe(0)
        ->and($result['insurer_cents'])->toBe(500000);
});

test('the amount over the ceiling and the uncovered quota stay with the patient and the totals always add up', function (): void {
    $result = (new MultiPayerSplitter)->split(1000000, [
        ['payer_type' => 'unisalute', 'payer_name' => 'UniSalute', 'coverage_percent' => 80.0, 'deductible_remaining' => 250.0, 'copay_percent' => 10.0, 'ceiling_remaining' => 5000.0],
    ]);

    $claim = $result['claims'][0];

    // 10000.00 * 80% = 8000.00 covered pool, 2000.00 uncovered; deductible 250.00; co-pay 10% of 7750.00 = 775.00; base cover 6975.00; ceiling 5000.00.
    expect($claim['uncovered_cents'])->toBe(200000)
        ->and($claim['deductible_cents'])->toBe(25000)
        ->and($claim['copay_cents'])->toBe(77500)
        ->and($claim['covered_cents'])->toBe(500000)
        ->and($claim['excess_cents'])->toBe(197500)
        ->and($result['patient_cents'])->toBe(500000)
        ->and($result['insurer_cents'] + $result['patient_cents'])->toBe(1000000);
});

test('without payers the patient owes everything', function (): void {
    $result = (new MultiPayerSplitter)->split(123456, []);

    expect($result['claims'])->toBe([])->and($result['patient_cents'])->toBe(123456)->and($result['insurer_cents'])->toBe(0);
});
