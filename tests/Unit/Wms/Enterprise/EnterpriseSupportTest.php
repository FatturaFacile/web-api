<?php

declare(strict_types=1);

use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Enterprise\Models\WmsCarrierService;
use Modules\Wms\Enterprise\Services\LoadUnitPutawayService;
use Modules\Wms\Enterprise\Services\ShipmentRating;
use Modules\Wms\Picking\Support\Gs1;

test('an SSCC with the load unit extension digit has a valid mod-10 check digit', function (): void {
    $sscc = Gs1::sscc('0614141', 42, 3);

    expect($sscc)->toHaveLength(18)
        ->and($sscc[0])->toBe('3')
        ->and(Gs1::isValidSscc($sscc))->toBeTrue()
        ->and(Gs1::sscc('0614141', 42, 0))->not->toBe($sscc);
});

test('every container type has a tare and only pallets and cages carry other units', function (): void {
    foreach (ContainerType::cases() as $type) {
        expect(is_numeric($type->tareKg()))->toBeTrue();
    }

    expect(ContainerType::EuroPallet->isCarrier())->toBeTrue()
        ->and(ContainerType::RollCage->isCarrier())->toBeTrue()
        ->and(ContainerType::Carton->isCarrier())->toBeFalse()
        ->and(ContainerType::Tote->isCarrier())->toBeFalse()
        ->and(ContainerType::EuroPallet->footprint())->toBe(['length_cm' => '120.00', 'width_cm' => '80.00'])
        ->and(ContainerType::Carton->footprint())->toBeNull();
});

test('the editable and terminal states of a load unit do not overlap', function (): void {
    expect(array_intersect(LoadUnitStatus::editable(), LoadUnitStatus::terminal()))->toBe([])
        ->and(LoadUnitStatus::values())->toContain('created', 'open', 'sealed', 'stored', 'in_transit', 'staged', 'shipped', 'consumed', 'damaged');
});

test('the volumetric weight is the volume in cm3 over the divisor of the service', function (): void {
    $rating = new ShipmentRating;

    expect($rating->volumetricWeight('0.96', 5000))->toBe('192.000')
        ->and($rating->volumetricWeight('0.05', 4000))->toBe('12.500')
        ->and($rating->volumetricWeight(null, 5000))->toBe('0.000')
        ->and($rating->volumetricWeight('1', 0))->toBe('0.000');
});

test('the chargeable weight is the higher of the real and the volumetric weight', function (): void {
    $rating = new ShipmentRating;

    expect($rating->chargeable('45', '192'))->toBe('192.000')
        ->and($rating->chargeable('300', '192'))->toBe('300.000');
});

test('the price is the cheapest rate card row of the zone that covers the weight', function (): void {
    $service = new WmsCarrierService(['rate_card' => [
        ['zone' => 'CH', 'max_weight_kg' => 30, 'price' => 12.5],
        ['zone' => 'CH', 'max_weight_kg' => 1000, 'price' => 80],
        ['zone' => 'EU', 'max_weight_kg' => 1000, 'price' => 150],
    ]]);
    $rating = new ShipmentRating;

    expect($rating->price($service, 'CH', '20'))->toBe('12.50')
        ->and($rating->price($service, 'CH', '45'))->toBe('80.00')
        ->and($rating->price($service, 'EU', '45'))->toBe('150.00')
        ->and($rating->price($service, 'US', '45'))->toBeNull()
        ->and($rating->price($service, 'CH', '2000'))->toBeNull()
        ->and($rating->price($service, null, '20'))->toBe('12.50');
});

test('the putaway score weights add up to one hundred', function (): void {
    expect(array_sum(LoadUnitPutawayService::WEIGHTS))->toBe(100);
});

test('every backend text of the enterprise WMS exists in the four languages', function (): void {
    $reference = require __DIR__.'/../../../../lang/en/wms_enterprise.php';

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = require __DIR__.'/../../../../lang/'.$locale.'/wms_enterprise.php';

        foreach ($reference as $group => $entries) {
            expect(array_keys($texts[$group]))->toBe(array_keys($entries), "{$locale}.{$group}");

            foreach ($texts[$group] as $key => $text) {
                expect(trim($text))->not->toBe('', "{$locale}.{$group}.{$key}");
                preg_match_all('/:[a-z_]+/', $entries[$key], $expected);
                preg_match_all('/:[a-z_]+/', $text, $actual);
                expect($actual[0])->toEqualCanonicalizing($expected[0], "placeholders {$locale}.{$group}.{$key}");
            }
        }
    }
});
