<?php

declare(strict_types=1);

use Modules\DangerousGoods\Domain\Services\MixedLoadingCompatibilityValidator;

require_once __DIR__.'/DangerousGoodsUnitSupport.php';

test('goods of compatible classes load together', function (): void {
    $result = (new MixedLoadingCompatibilityValidator)->validate([
        dgLine(['key' => 'a', 'hazardClass' => '3']),
        dgLine(['key' => 'b', 'hazardClass' => '9', 'labels' => []]),
        dgLine(['key' => 'c', 'hazardClass' => '2.2']),
    ], dgRules());

    expect($result->violations)->toBe([])
        ->and($result->hasProhibited())->toBeFalse()
        ->and($result->hasConditional())->toBeFalse();
});

test('a prohibited pair is reported with its reason and blocks the load', function (): void {
    $result = (new MixedLoadingCompatibilityValidator)->validate([
        dgLine(['key' => 'liquid', 'hazardClass' => '3']),
        dgLine(['key' => 'oxidiser', 'hazardClass' => '5.1', 'labels' => []]),
    ], dgRules());

    expect($result->hasProhibited())->toBeTrue()
        ->and($result->violations)->toHaveCount(1)
        ->and($result->violations[0])->toMatchArray([
            'line_a' => 'liquid', 'line_b' => 'oxidiser', 'class_a' => '3', 'class_b' => '5.1', 'rule' => 'prohibited', 'reason_code' => 'OXIDISER_FLAMMABLE_LIQUID',
        ]);
});

test('the rules are symmetric: the order of the lines does not matter', function (): void {
    $validator = new MixedLoadingCompatibilityValidator;

    $forward = $validator->validate([dgLine(['key' => 'a', 'hazardClass' => '1', 'classificationCode' => '1.1D']), dgLine(['key' => 'b', 'hazardClass' => '8'])], dgRules());
    $backward = $validator->validate([dgLine(['key' => 'b', 'hazardClass' => '8']), dgLine(['key' => 'a', 'hazardClass' => '1', 'classificationCode' => '1.1D'])], dgRules());

    expect($forward->hasProhibited())->toBeTrue()->and($backward->hasProhibited())->toBeTrue();
});

test('a conditional pair needs a segregation but does not block the load', function (): void {
    $result = (new MixedLoadingCompatibilityValidator)->validate([
        dgLine(['key' => 'toxic', 'hazardClass' => '6.1']),
        dgLine(['key' => 'acid', 'hazardClass' => '8']),
    ], dgRules());

    expect($result->hasProhibited())->toBeFalse()
        ->and($result->hasConditional())->toBeTrue()
        ->and($result->ofRule('conditional_segregation')[0]['reason_code'])->toBe('ACIDS_CYANIDES');
});

test('the strictest rule wins when a pair matches several rules', function (): void {
    // The subsidiary label 8 makes the flammable liquid conditional with the acid, the class 5.1 line makes it prohibited.
    $result = (new MixedLoadingCompatibilityValidator)->validate([
        dgLine(['key' => 'liquid', 'hazardClass' => '3', 'labels' => ['8']]),
        dgLine(['key' => 'other', 'hazardClass' => '5.1', 'labels' => ['8']]),
    ], dgRules());

    expect($result->violations)->toHaveCount(1)->and($result->violations[0]['rule'])->toBe('prohibited');
});

test('the subsidiary labels take part in the check', function (): void {
    $result = (new MixedLoadingCompatibilityValidator)->validate([
        dgLine(['key' => 'toxic-corrosive', 'hazardClass' => '2.3', 'labels' => ['8']]),
        dgLine(['key' => 'toxic', 'hazardClass' => '6.1']),
    ], dgRules());

    expect($result->hasConditional())->toBeTrue()
        ->and($result->violations[0])->toMatchArray(['class_a' => '8', 'class_b' => '6.1']);
});

test('class 1 explosives other than 1.4S are prohibited with every other class, 1.4S mixes freely', function (): void {
    $validator = new MixedLoadingCompatibilityValidator;

    $dangerous = $validator->validate([dgLine(['key' => 'boom', 'hazardClass' => '1', 'classificationCode' => '1.1D', 'labels' => ['1.1D']]), dgLine(['key' => 'liquid', 'hazardClass' => '3'])], dgRules());
    $safe = $validator->validate([dgLine(['key' => 'cartridge', 'hazardClass' => '1', 'classificationCode' => '1.4S', 'labels' => ['1.4S']]), dgLine(['key' => 'liquid', 'hazardClass' => '3'])], dgRules());

    expect($dangerous->hasProhibited())->toBeTrue()->and($safe->violations)->toBe([]);
});

test('the labels are normalised to the class number', function (): void {
    $validator = new MixedLoadingCompatibilityValidator;

    expect($validator->normalizeClass('9A'))->toBe('9')
        ->and($validator->normalizeClass('1.4G'))->toBe('1')
        ->and($validator->normalizeClass('2.1'))->toBe('2.1')
        ->and($validator->normalizeClass('8'))->toBe('8')
        ->and($validator->normalizeClass('x'))->toBeNull();
});

test('every pair of lines is checked, not only neighbours', function (): void {
    $result = (new MixedLoadingCompatibilityValidator)->validate([
        dgLine(['key' => 'a', 'hazardClass' => '3']),
        dgLine(['key' => 'b', 'hazardClass' => '9']),
        dgLine(['key' => 'c', 'hazardClass' => '5.1']),
    ], dgRules());

    expect($result->violations)->toHaveCount(1)
        ->and([$result->violations[0]['line_a'], $result->violations[0]['line_b']])->toBe(['a', 'c']);
});

test('a single line or an empty transport has nothing to conflict with', function (): void {
    $validator = new MixedLoadingCompatibilityValidator;

    expect($validator->validate([], dgRules())->violations)->toBe([])
        ->and($validator->validate([dgLine()], dgRules())->violations)->toBe([]);
});

test('an allowed rule never produces a violation', function (): void {
    $rules = [['class_a' => '3', 'class_b' => '9', 'rule' => 'allowed', 'reason_code' => 'NONE', 'source' => 'adr_7_5_2']];

    expect((new MixedLoadingCompatibilityValidator)->validate([dgLine(['hazardClass' => '3']), dgLine(['hazardClass' => '9'])], $rules)->violations)->toBe([]);
});
