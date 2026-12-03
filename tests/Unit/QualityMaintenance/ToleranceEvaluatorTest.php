<?php

declare(strict_types=1);

use Modules\QualityMaintenance\Domain\Services\ToleranceEvaluator;

beforeEach(function (): void {
    $this->evaluator = new ToleranceEvaluator;
});

test('a value well inside the band passes', function (): void {
    expect($this->evaluator->evaluateQuantitative(10.0, 9.0, 11.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(10.5, 9.0, 11.0, 10.0, 10.0))->toBe(ToleranceEvaluator::Pass);
});

test('the limits themselves are inside the band: a value on a limit is a warning, not a failure', function (): void {
    expect($this->evaluator->evaluateQuantitative(9.0, 9.0, 11.0))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluateQuantitative(11.0, 9.0, 11.0))->toBe(ToleranceEvaluator::Warning);
});

test('a value beyond a limit fails', function (): void {
    expect($this->evaluator->evaluateQuantitative(8.99, 9.0, 11.0))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluateQuantitative(11.01, 9.0, 11.0))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluateQuantitative(-1000.0, 9.0, 11.0))->toBe(ToleranceEvaluator::Fail);
});

test('floating point noise below a nanounit does not turn a boundary reading into a failure', function (): void {
    expect($this->evaluator->evaluateQuantitative(9.0 - 1.0E-10, 9.0, 11.0))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluateQuantitative(11.0 + 1.0E-10, 9.0, 11.0))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluateQuantitative(9.0 - 1.0E-6, 9.0, 11.0))->toBe(ToleranceEvaluator::Fail);
});

test('the warning band is the margin percentage of the band width from each limit', function (): void {
    // Band width 2, margin 10% => 0.2 from each limit.
    expect($this->evaluator->evaluateQuantitative(9.19, 9.0, 11.0, 10.0))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluateQuantitative(9.2, 9.0, 11.0, 10.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(10.81, 9.0, 11.0, 10.0))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluateQuantitative(10.8, 9.0, 11.0, 10.0))->toBe(ToleranceEvaluator::Pass);
});

test('a zero margin never warns and a negative margin is treated as zero', function (): void {
    expect($this->evaluator->evaluateQuantitative(9.0, 9.0, 11.0, 0.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(9.0, 9.0, 11.0, -5.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(8.9, 9.0, 11.0, 0.0))->toBe(ToleranceEvaluator::Fail);
});

test('a 100 percent margin makes every value inside the band a warning', function (): void {
    expect($this->evaluator->evaluateQuantitative(10.0, 9.0, 11.0, 100.0))->toBe(ToleranceEvaluator::Warning);
});

test('with only a lower limit the reference width is the distance of the nominal from that limit', function (): void {
    // Limit 3, nominal 5 => reference 2, warning inside 0.2 of the limit.
    expect($this->evaluator->evaluateQuantitative(5.0, 3.0, null, 10.0, 5.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(3.3, 3.0, null, 10.0, 5.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(3.1, 3.0, null, 10.0, 5.0))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluateQuantitative(2.9, 3.0, null, 10.0, 5.0))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluateQuantitative(1.0E6, 3.0, null, 10.0, 5.0))->toBe(ToleranceEvaluator::Pass);
});

test('with only an upper limit a value above it fails and the warning band sits under it', function (): void {
    // Limit 72, no nominal => reference 72, warning inside 7.2 of the limit.
    expect($this->evaluator->evaluateQuantitative(60.0, null, 72.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(66.0, null, 72.0))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluateQuantitative(72.0, null, 72.0))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluateQuantitative(72.5, null, 72.0))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluateQuantitative(-500.0, null, 72.0))->toBe(ToleranceEvaluator::Pass);
});

test('a single limit equal to the nominal has a zero reference width and never warns', function (): void {
    expect($this->evaluator->evaluateQuantitative(0.0, null, 0.0, 10.0, 0.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(0.001, null, 0.0, 10.0, 0.0))->toBe(ToleranceEvaluator::Fail);
});

test('a zero width band accepts only that value', function (): void {
    expect($this->evaluator->evaluateQuantitative(10.0, 10.0, 10.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(10.0 + 1.0E-10, 10.0, 10.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(10.1, 10.0, 10.0))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluateQuantitative(9.9, 10.0, 10.0))->toBe(ToleranceEvaluator::Fail);
});

test('without limits the characteristic cannot fail', function (): void {
    expect($this->evaluator->evaluateQuantitative(123.0, null, null))->toBe(ToleranceEvaluator::Pass);
});

test('negative limits work like positive ones', function (): void {
    expect($this->evaluator->evaluateQuantitative(-10.0, -11.0, -9.0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQuantitative(-11.05, -11.0, -9.0))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluateQuantitative(-9.1, -11.0, -9.0))->toBe(ToleranceEvaluator::Warning);
});

test('a qualitative verdict is taken as it is and an unknown one is refused', function (): void {
    expect($this->evaluator->evaluateQualitative('pass'))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateQualitative('fail'))->toBe(ToleranceEvaluator::Fail)
        ->and(fn () => $this->evaluator->evaluateQualitative('maybe'))->toThrow(InvalidArgumentException::class);
});

test('an attribute characteristic fails above the allowed defects and no maximum means zero defects', function (): void {
    expect($this->evaluator->evaluateAttribute(0, null))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateAttribute(1, null))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluateAttribute(0, 0))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateAttribute(2, 2))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluateAttribute(3, 2))->toBe(ToleranceEvaluator::Fail);
});

test('the dispatcher reads the decimal strings of the database and defaults the margin to ten percent', function (): void {
    $spec = ['nominal' => '10.000000', 'lsl' => '9.000000', 'usl' => '11.000000', 'warning_margin_pct' => '10.00', 'max_defects' => null];

    expect($this->evaluator->evaluate('quantitative', $spec, '10.000000', null, null))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluate('quantitative', $spec, '9.100000', null, null))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluate('quantitative', $spec, '8.500000', null, null))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluate('quantitative', ['lsl' => 9, 'usl' => 11], 9.1, null, null))->toBe(ToleranceEvaluator::Warning)
        ->and($this->evaluator->evaluate('quantitative', ['lsl' => '', 'usl' => '11'], 12.0, null, null))->toBe(ToleranceEvaluator::Fail);
});

test('the dispatcher answers null while the value of the characteristic is still missing', function (): void {
    expect($this->evaluator->evaluate('quantitative', ['lsl' => 1, 'usl' => 2], null, null, null))->toBeNull()
        ->and($this->evaluator->evaluate('qualitative', [], null, null, null))->toBeNull()
        ->and($this->evaluator->evaluate('attribute', ['max_defects' => 1], null, null, null))->toBeNull();
});

test('the dispatcher evaluates the qualitative and attribute types and refuses an unknown type', function (): void {
    expect($this->evaluator->evaluate('qualitative', [], null, null, 'fail'))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluate('attribute', ['max_defects' => 2], null, 2, null))->toBe(ToleranceEvaluator::Pass)
        ->and($this->evaluator->evaluate('attribute', ['max_defects' => 2], null, 3, null))->toBe(ToleranceEvaluator::Fail)
        ->and($this->evaluator->evaluate('attribute', [], null, 0, null))->toBe(ToleranceEvaluator::Pass)
        ->and(fn () => $this->evaluator->evaluate('visual', [], null, null, null))->toThrow(InvalidArgumentException::class);
});
