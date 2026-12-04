<?php

declare(strict_types=1);

use Modules\CustomFields\Domain\Rules\ConditionEvaluator;

function cfRule(string $combinator, array $conditions): array
{
    return ['combinator' => $combinator, 'conditions' => $conditions];
}

test('an empty or missing rule always passes', function (): void {
    $evaluator = new ConditionEvaluator;

    expect($evaluator->passes(null, []))->toBeTrue()
        ->and($evaluator->passes(['combinator' => 'and', 'conditions' => []], ['a' => 1]))->toBeTrue();
});

test('the operators compare the value of the context', function (array $condition, array $context, bool $expected): void {
    expect((new ConditionEvaluator)->passes(cfRule('and', [$condition]), $context))->toBe($expected);
})->with([
    'eq text' => [['field' => 'type', 'operator' => 'eq', 'value' => 'B2B'], ['type' => 'B2B'], true],
    'eq number as text' => [['field' => 'qty', 'operator' => 'eq', 'value' => '5'], ['qty' => 5], true],
    'eq boolean' => [['field' => 'vip', 'operator' => 'eq', 'value' => true], ['vip' => true], true],
    'neq' => [['field' => 'type', 'operator' => 'neq', 'value' => 'B2B'], ['type' => 'B2C'], true],
    'in' => [['field' => 'country', 'operator' => 'in', 'value' => ['IT', 'CH']], ['country' => 'CH'], true],
    'in miss' => [['field' => 'country', 'operator' => 'in', 'value' => ['IT', 'CH']], ['country' => 'DE'], false],
    'not_in' => [['field' => 'country', 'operator' => 'not_in', 'value' => ['IT', 'CH']], ['country' => 'DE'], true],
    'gt' => [['field' => 'total', 'operator' => 'gt', 'value' => 100], ['total' => 150], true],
    'gt equal' => [['field' => 'total', 'operator' => 'gt', 'value' => 100], ['total' => 100], false],
    'gte' => [['field' => 'total', 'operator' => 'gte', 'value' => 100], ['total' => 100], true],
    'lt' => [['field' => 'total', 'operator' => 'lt', 'value' => 100], ['total' => 99.5], true],
    'lte' => [['field' => 'total', 'operator' => 'lte', 'value' => 100], ['total' => 100.01], false],
    'gt with text is false' => [['field' => 'total', 'operator' => 'gt', 'value' => 100], ['total' => 'abc'], false],
    'empty missing' => [['field' => 'note', 'operator' => 'empty'], [], true],
    'empty blank text' => [['field' => 'note', 'operator' => 'empty'], ['note' => ''], true],
    'not_empty' => [['field' => 'note', 'operator' => 'not_empty'], ['note' => 'x'], true],
    'contains text' => [['field' => 'name', 'operator' => 'contains', 'value' => 'ACME'], ['name' => 'The Acme Corp'], true],
    'contains list' => [['field' => 'tags', 'operator' => 'contains', 'value' => 'b'], ['tags' => ['a', 'b']], true],
    'dotted path' => [['field' => 'custom.level', 'operator' => 'eq', 'value' => 'gold'], ['custom' => ['level' => 'gold']], true],
]);

test('and needs every condition and or needs one', function (): void {
    $evaluator = new ConditionEvaluator;
    $conditions = [
        ['field' => 'a', 'operator' => 'eq', 'value' => 1],
        ['field' => 'b', 'operator' => 'eq', 'value' => 2],
    ];

    expect($evaluator->passes(cfRule('and', $conditions), ['a' => 1, 'b' => 3]))->toBeFalse()
        ->and($evaluator->passes(cfRule('or', $conditions), ['a' => 1, 'b' => 3]))->toBeTrue()
        ->and($evaluator->passes(cfRule('or', $conditions), ['a' => 0, 'b' => 3]))->toBeFalse();
});

test('groups nest with their own combinator', function (): void {
    $rule = cfRule('and', [
        ['field' => 'type', 'operator' => 'eq', 'value' => 'B2B'],
        cfRule('or', [
            ['field' => 'country', 'operator' => 'eq', 'value' => 'IT'],
            ['field' => 'country', 'operator' => 'eq', 'value' => 'CH'],
        ]),
    ]);
    $evaluator = new ConditionEvaluator;

    expect($evaluator->passes($rule, ['type' => 'B2B', 'country' => 'CH']))->toBeTrue()
        ->and($evaluator->passes($rule, ['type' => 'B2B', 'country' => 'DE']))->toBeFalse()
        ->and($evaluator->passes($rule, ['type' => 'B2C', 'country' => 'IT']))->toBeFalse();
});

test('problems reports an unknown operator, combinator or an empty field and collects the fields read', function (): void {
    $evaluator = new ConditionEvaluator;
    $fields = [];

    expect($evaluator->problems(cfRule('and', [['field' => 'a', 'operator' => 'eq', 'value' => 1]]), $fields))->toBe([])
        ->and($fields)->toBe(['a'])
        ->and($evaluator->problems(cfRule('xor', []), $fields))->not->toBe([])
        ->and($evaluator->problems(cfRule('and', [['field' => 'a', 'operator' => 'matches', 'value' => 1]]), $fields))->not->toBe([])
        ->and($evaluator->problems(cfRule('and', [['field' => '', 'operator' => 'eq', 'value' => 1]]), $fields))->not->toBe([]);
});
