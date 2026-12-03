<?php

declare(strict_types=1);

use Modules\HumanResources\Services\Reconciliation\PayableHours;

/**
 * @param  list<array{rule_code: string|null, basis: string|null, minutes: int, premium_percent: string|null, wage_type_code: string|null}>  $tiers
 */
function recHours(int $worked, array $tiers = [], int $night = 0, int $sundayHoliday = 0, int $paid = 0, int $unpaid = 0, int $sick = 0, int $accident = 0, int $credited = 0, int $target = 0, int $fteTarget = 0): PayableHours
{
    return PayableHours::compute($worked, $tiers, $night, $sundayHoliday, ['paid' => $paid, 'unpaid' => $unpaid, 'sick' => $sick, 'accident' => $accident], $credited, $target, $fteTarget);
}

function recTier(string $code, int $minutes, ?string $wage = '1500'): array
{
    return ['rule_code' => $code, 'basis' => 'daily', 'minutes' => $minutes, 'premium_percent' => '25', 'wage_type_code' => $wage];
}

test('worked time splits into ordinary and overtime tiers', function (): void {
    $hours = recHours(2640, [recTier('D1', 120), recTier('D2', 60)]);

    expect($hours->workedMinutes)->toBe(2640)
        ->and($hours->overtimeMinutes)->toBe(180)
        ->and($hours->ordinaryMinutes)->toBe(2460)
        ->and($hours->ordinaryMinutes + $hours->overtimeMinutes)->toBe($hours->workedMinutes);
});

test('overtime can never exceed worked time in the ordinary part', function (): void {
    expect(recHours(60, [recTier('D1', 90)])->ordinaryMinutes)->toBe(0);
});

test('payable time is worked plus credited and the balance is measured on the contract target', function (): void {
    $hours = recHours(9600, credited: 960, target: 10560);

    expect($hours->payableMinutes())->toBe(10560)
        ->and($hours->balanceMinutes())->toBe(0)
        ->and(recHours(9000, credited: 480, target: 10080)->balanceMinutes())->toBe(-600);
});

test('minutes are converted to decimal hours with two places', function (): void {
    expect(PayableHours::hours(480))->toBe('8.00')
        ->and(PayableHours::hours(90))->toBe('1.50')
        ->and(PayableHours::hours(10))->toBe('0.17')
        ->and(PayableHours::hours(-600))->toBe('-10.00');
});

test('the array form carries minutes and hours of every figure and the tiers', function (): void {
    $array = recHours(2520, [recTier('D1', 120)], night: 60, sundayHoliday: 480, paid: 480, unpaid: 480, sick: 960, accident: 480, credited: 1440, target: 3000, fteTarget: 2520)->toArray();

    expect($array)->toMatchArray([
        'worked_minutes' => 2520, 'worked_hours' => '42.00',
        'ordinary_minutes' => 2400, 'ordinary_hours' => '40.00',
        'overtime_minutes' => 120, 'overtime_hours' => '2.00',
        'night_minutes' => 60, 'night_hours' => '1.00',
        'sunday_holiday_minutes' => 480, 'sunday_holiday_hours' => '8.00',
        'paid_leave_minutes' => 480, 'unpaid_leave_minutes' => 480, 'sick_minutes' => 960, 'accident_minutes' => 480,
        'credited_minutes' => 1440, 'payable_minutes' => 3960, 'payable_hours' => '66.00',
        'target_minutes' => 3000, 'fte_target_minutes' => 2520, 'fte_target_hours' => '42.00',
        'balance_minutes' => 960, 'balance_hours' => '16.00',
    ])->and($array['overtime_tiers'])->toBe([[
        'rule_code' => 'D1', 'basis' => 'daily', 'minutes' => 120, 'premium_percent' => '25', 'wage_type_code' => '1500', 'hours' => '2.00',
    ]]);
});

test('breakdowns add up and tiers of the same rule are merged', function (): void {
    $first = recHours(2400, [recTier('D1', 60)], night: 30, paid: 480, credited: 480, target: 2400, fteTarget: 2400);
    $second = recHours(1200, [recTier('D1', 30), recTier('D2', 15)], sick: 960, target: 1200, fteTarget: 1200);

    $total = PayableHours::sum([$first, $second]);

    expect($total->workedMinutes)->toBe(3600)
        ->and($total->overtimeMinutes)->toBe(105)
        ->and($total->ordinaryMinutes)->toBe(3495)
        ->and($total->nightMinutes)->toBe(30)
        ->and($total->paidLeaveMinutes)->toBe(480)
        ->and($total->sickMinutes)->toBe(960)
        ->and($total->targetMinutes)->toBe(3600)
        ->and($total->overtimeTiers)->toHaveCount(2)
        ->and($total->overtimeTiers[0]['rule_code'])->toBe('D1')
        ->and($total->overtimeTiers[0]['minutes'])->toBe(90)
        ->and($total->overtimeTiers[1]['minutes'])->toBe(15);
});

test('a stored snapshot rebuilds to the same figures', function (): void {
    $original = recHours(2520, [recTier('D1', 120, null)], night: 60, sundayHoliday: 480, paid: 480, credited: 480, target: 3000, fteTarget: 2520);

    $rebuilt = PayableHours::fromArray($original->toArray());

    expect($rebuilt->toArray())->toBe($original->toArray());
});

test('summing nothing gives zeros', function (): void {
    $total = PayableHours::sum([]);

    expect($total->workedMinutes)->toBe(0)->and($total->overtimeTiers)->toBe([])->and($total->toArray()['payable_hours'])->toBe('0.00');
});
