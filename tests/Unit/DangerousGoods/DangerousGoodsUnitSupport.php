<?php

declare(strict_types=1);

use Modules\DangerousGoods\Domain\Enums\QuantityBasis;
use Modules\DangerousGoods\Domain\ValueObjects\AdrLine;

/**
 * Builders of the dangerous goods unit tests: an ADR line of a transport unit with sensible defaults (UN 1263 paint, category 2, litres).
 *
 * @param  array<string, mixed>  $overrides  any constructor argument of AdrLine
 */
function dgLine(array $overrides = []): AdrLine
{
    $arguments = array_merge([
        'key' => 'line-'.bin2hex(random_bytes(3)),
        'productId' => null,
        'label' => 'Paint',
        'unNumber' => '1263',
        'hazardClass' => '3',
        'labels' => [],
        'packingGroup' => 'II',
        'classificationCode' => 'F1',
        'transportCategory' => 2,
        'tunnelCode' => 'D/E',
        'basis' => QuantityBasis::Litres,
        'quantity' => 1.0,
        'properShippingNames' => ['it' => 'VERNICI', 'de' => 'FARBE', 'fr' => 'PEINTURE', 'en' => 'PAINT'],
    ], $overrides);

    return new AdrLine(...$arguments);
}

/**
 * @return list<array{class_a: string, class_b: string, rule: string, reason_code: string, source: string}>
 */
function dgRules(): array
{
    return [
        ['class_a' => '1', 'class_b' => '3', 'rule' => 'prohibited', 'reason_code' => 'EXPLOSIVES_ISOLATED', 'source' => 'adr_7_5_2'],
        ['class_a' => '1', 'class_b' => '8', 'rule' => 'prohibited', 'reason_code' => 'EXPLOSIVES_ISOLATED', 'source' => 'adr_7_5_2'],
        ['class_a' => '3', 'class_b' => '5.1', 'rule' => 'prohibited', 'reason_code' => 'OXIDISER_FLAMMABLE_LIQUID', 'source' => 'adr_7_5_2'],
        ['class_a' => '6.1', 'class_b' => '8', 'rule' => 'conditional_segregation', 'reason_code' => 'ACIDS_CYANIDES', 'source' => 'adr_7_5_2'],
        ['class_a' => '3', 'class_b' => '8', 'rule' => 'conditional_segregation', 'reason_code' => 'FLAMMABLE_CORROSIVE_STORAGE', 'source' => 'suva_vkf'],
    ];
}
