<?php

declare(strict_types=1);

use Modules\QualityMaintenance\Domain\Services\ConditionEvaluator;

beforeEach(function (): void {
    $this->evaluator = new ConditionEvaluator;
});

test('with direction above a value at or over a threshold escalates', function (): void {
    expect($this->evaluator->evaluate(2.0, 'above', 4.5, 7.1))->toBe(ConditionEvaluator::Normal)
        ->and($this->evaluator->evaluate(4.49, 'above', 4.5, 7.1))->toBe(ConditionEvaluator::Normal)
        ->and($this->evaluator->evaluate(4.5, 'above', 4.5, 7.1))->toBe(ConditionEvaluator::Warning)
        ->and($this->evaluator->evaluate(7.09, 'above', 4.5, 7.1))->toBe(ConditionEvaluator::Warning)
        ->and($this->evaluator->evaluate(7.1, 'above', 4.5, 7.1))->toBe(ConditionEvaluator::Critical)
        ->and($this->evaluator->evaluate(99.0, 'above', 4.5, 7.1))->toBe(ConditionEvaluator::Critical);
});

test('with direction below a value at or under a threshold escalates', function (): void {
    expect($this->evaluator->evaluate(5.0, 'below', 3.0, 1.0))->toBe(ConditionEvaluator::Normal)
        ->and($this->evaluator->evaluate(3.01, 'below', 3.0, 1.0))->toBe(ConditionEvaluator::Normal)
        ->and($this->evaluator->evaluate(3.0, 'below', 3.0, 1.0))->toBe(ConditionEvaluator::Warning)
        ->and($this->evaluator->evaluate(1.01, 'below', 3.0, 1.0))->toBe(ConditionEvaluator::Warning)
        ->and($this->evaluator->evaluate(1.0, 'below', 3.0, 1.0))->toBe(ConditionEvaluator::Critical)
        ->and($this->evaluator->evaluate(-4.0, 'below', 3.0, 1.0))->toBe(ConditionEvaluator::Critical);
});

test('equal warning and critical thresholds jump straight to critical', function (): void {
    expect($this->evaluator->evaluate(5.0, 'above', 5.0, 5.0))->toBe(ConditionEvaluator::Critical)
        ->and($this->evaluator->evaluate(4.9, 'above', 5.0, 5.0))->toBe(ConditionEvaluator::Normal);
});

test('an unknown direction is refused', function (): void {
    expect(fn () => $this->evaluator->evaluate(1.0, 'sideways', 1.0, 2.0))->toThrow(InvalidArgumentException::class);
});

test('the thresholds must be reached warning first in the direction of the rule', function (): void {
    expect($this->evaluator->thresholdsAreCoherent('above', 4.5, 7.1))->toBeTrue()
        ->and($this->evaluator->thresholdsAreCoherent('above', 5.0, 5.0))->toBeTrue()
        ->and($this->evaluator->thresholdsAreCoherent('above', 8.0, 7.0))->toBeFalse()
        ->and($this->evaluator->thresholdsAreCoherent('below', 3.0, 1.0))->toBeTrue()
        ->and($this->evaluator->thresholdsAreCoherent('below', 2.0, 2.0))->toBeTrue()
        ->and($this->evaluator->thresholdsAreCoherent('below', 1.0, 3.0))->toBeFalse();
});
