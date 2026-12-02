<?php

declare(strict_types=1);

use Modules\TransferPricing\Domain\Enums\CorridorStatus;
use Modules\TransferPricing\Domain\Enums\CostClassification;
use Modules\TransferPricing\Domain\Enums\ProfitLevelIndicator;
use Modules\TransferPricing\Domain\Services\CenterPerformance;
use Modules\TransferPricing\Domain\Services\Cents;
use Modules\TransferPricing\Domain\Services\CorridorEvaluator;
use Modules\TransferPricing\Domain\Services\CostClassifier;
use Modules\TransferPricing\Domain\Services\LargestRemainder;

test('the largest remainder split adds up to the amount to the cent and is deterministic', function (): void {
    $split = LargestRemainder::split(10000, ['a' => 1, 'b' => 1, 'c' => 1]);

    expect(array_sum($split))->toBe(10000)
        ->and($split)->toBe(['a' => 3334, 'b' => 3333, 'c' => 3333])
        ->and(LargestRemainder::split(10000, ['a' => 1, 'b' => 1, 'c' => 1]))->toBe($split);

    $weighted = LargestRemainder::split(100, ['x' => 33.33, 'y' => 33.33, 'z' => 33.34]);
    expect(array_sum($weighted))->toBe(100)->and(LargestRemainder::split(-500, ['a' => 1, 'b' => 2]))->toBe(['a' => -167, 'b' => -333]);
    expect(LargestRemainder::split(100, ['a' => 0, 'b' => 0]))->toBe(['a' => 0, 'b' => 0]);
});

test('the cents helpers round half away from zero and format two decimals', function (): void {
    expect(Cents::from('10.005'))->toBe(1001)
        ->and(Cents::from('-10.005'))->toBe(-1001)
        ->and(Cents::format(-5))->toBe('-0.05')
        ->and(Cents::format(123456))->toBe('1234.56')
        ->and(Cents::percent(100000, '5'))->toBe(5000)
        ->and(Cents::ratioPercent(50, 1000))->toBe(5.0)
        ->and(Cents::ratioPercent(1, 0))->toBeNull();
});

test('shareholder and pass-through costs are recognised by rule or keyword, the rest is eligible', function (): void {
    $classifier = new CostClassifier(['board meeting', 'investor relations'], ['pass-through']);

    expect($classifier->classify(['description' => 'Board Meeting Q1', 'nature_type' => 'opex']))->toBe(CostClassification::SHAREHOLDER_COST_EXCLUDED)
        ->and($classifier->classify(['description' => 'Licence pass-through', 'nature_type' => 'opex']))->toBe(CostClassification::PASS_THROUGH_NO_MARKUP)
        ->and($classifier->classify(['description' => 'Payroll IT', 'nature_type' => 'direct_labor']))->toBe(CostClassification::ELIGIBLE_DIRECT)
        ->and($classifier->classify(['description' => 'Rent', 'nature_type' => 'fixed_overhead']))->toBe(CostClassification::ELIGIBLE_INDIRECT);

    $rules = [['match' => ['account_code' => '6100'], 'classification' => 'PASS_THROUGH_NO_MARKUP']];
    expect($classifier->classify(['description' => 'Board meeting', 'account_code' => '6100'], $rules))->toBe(CostClassification::PASS_THROUGH_NO_MARKUP);
});

test('the corridor status separates within, warning and out of range', function (): void {
    $evaluator = new CorridorEvaluator;

    expect($evaluator->status(6.0, 4.0, 8.0, 10))->toBe(CorridorStatus::WITHIN_IQR)
        ->and($evaluator->status(4.2, 4.0, 8.0, 10))->toBe(CorridorStatus::WARNING_NEAR_BOUNDARY)
        ->and($evaluator->status(7.9, 4.0, 8.0, 10))->toBe(CorridorStatus::WARNING_NEAR_BOUNDARY)
        ->and($evaluator->status(3.9, 4.0, 8.0, 10))->toBe(CorridorStatus::OUT_OF_RANGE_BELOW_Q1)
        ->and($evaluator->status(8.1, 4.0, 8.0, 10))->toBe(CorridorStatus::OUT_OF_RANGE_ABOVE_Q3);
});

test('the profit level indicators and the adjustment to the median are consistent', function (): void {
    $evaluator = new CorridorEvaluator;

    // Eligible 100000, pass-through 20000, profit 5000.
    expect($evaluator->indicator(ProfitLevelIndicator::NET_COST_PLUS, 500000, 10000000, 2000000))->toBe(5.0)
        ->and($evaluator->indicator(ProfitLevelIndicator::ROS, 500000, 10000000, 2000000))->toBe(round(500000 / 12500000 * 100, 4))
        ->and($evaluator->indicator(ProfitLevelIndicator::BERRY_RATIO, 500000, 10000000, 2000000))->toBe(1.05)
        ->and($evaluator->indicator(ProfitLevelIndicator::ROCE, 500000, 10000000, 0, 5000000))->toBe(10.0)
        ->and($evaluator->indicator(ProfitLevelIndicator::NET_COST_PLUS, 1, 0, 0))->toBeNull();

    $up = $evaluator->adjustmentToMedian(ProfitLevelIndicator::NET_COST_PLUS, 8.0, 500000, 10000000, 2000000);
    expect($up['required_markup_cents'])->toBe(800000)->and($up['adjustment_cents'])->toBe(300000)->and($up['direction'])->toBe('TRUE_UP');

    $down = $evaluator->adjustmentToMedian(ProfitLevelIndicator::NET_COST_PLUS, 4.0, 500000, 10000000, 2000000);
    expect($down['adjustment_cents'])->toBe(-100000)->and($down['direction'])->toBe('TRUE_DOWN');

    // After the adjustment the ROS equals the target.
    $ros = $evaluator->adjustmentToMedian(ProfitLevelIndicator::ROS, 10.0, 0, 9000000, 0);
    expect($ros['required_markup_cents'])->toBe(1000000)->and($evaluator->adjustmentToMedian(ProfitLevelIndicator::NET_COST_PLUS, 5.0, 500000, 10000000, 0)['direction'])->toBe('NONE');
});

test('the center scorecard computes contribution margin, EBIT, ROCE and ROI', function (): void {
    $card = CenterPerformance::scorecard(1200000, 100000, 300000, 100000, 50000, 5000000);

    expect($card['contribution_margin'])->toBe('9500.00')
        ->and($card['ebit'])->toBe('8500.00')
        ->and($card['roce_pct'])->toBe(1.7)
        ->and($card['roi_pct'])->toBe(1.7)
        ->and(CenterPerformance::scorecard(100, 0, 0, 0, 0, 0)['roce_pct'])->toBeNull();
});
