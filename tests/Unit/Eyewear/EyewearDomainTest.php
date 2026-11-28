<?php

declare(strict_types=1);

use Modules\EyewearManufacturing\Domain\Enums\BagItemStatus;
use Modules\EyewearManufacturing\Domain\Enums\ComplianceFramework;
use Modules\EyewearManufacturing\Domain\Enums\LensType;
use Modules\EyewearManufacturing\Domain\Enums\ProductionStage;
use Modules\EyewearManufacturing\Domain\Enums\RegulatoryClass;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Domain\Services\BomExplosionCalculator;
use Modules\EyewearManufacturing\Domain\Services\Gs1Codes;
use Modules\EyewearManufacturing\Domain\Services\LaserMarkingFormatter;
use Modules\EyewearManufacturing\Domain\Services\PopDisplayEvaluator;
use Modules\EyewearManufacturing\Domain\Services\SampleBagReconciler;
use Modules\EyewearManufacturing\Domain\Services\ScrapCalculator;
use Modules\EyewearManufacturing\Domain\ValueObjects\CaliberLabel;

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ewRule(array $overrides = []): array
{
    return array_merge([
        'id' => 'r', 'colorway_id' => null, 'caliber_id' => null, 'component_type' => 'HINGE', 'component_code' => 'HINGE', 'description' => null, 'thickness_mm' => null,
        'quantity_per_unit' => 1, 'yield_factor' => 1, 'unit' => 'PCS', 'galvanic_finish' => null, 'stock_on_hand' => null,
    ], $overrides);
}

// --- Caliber ----------------------------------------------------------------------------------------------------------------------------------

test('a caliber is printed as 52□18-145 and parsed from its keyboard variants', function (): void {
    expect(CaliberLabel::parse('52□18-145')->label())->toBe('52□18-145')
        ->and(CaliberLabel::parse('54 17 145')->label())->toBe('54□17-145')
        ->and(CaliberLabel::parse('52x18-145')->slug())->toBe('52-18-145')
        ->and(CaliberLabel::parse('52-18-145')->lensWidth)->toBe(52)
        ->and((new CaliberLabel(48, 21, 140))->label())->toBe('48□21-140');
});

test('a caliber outside the realistic measures or in a wrong format is refused', function (): void {
    expect(fn () => CaliberLabel::parse('big'))->toThrow(EyewearException::class)
        ->and(fn () => CaliberLabel::parse('99□18-145'))->toThrow(EyewearException::class)
        ->and(fn () => new CaliberLabel(52, 2, 145))->toThrow(EyewearException::class);

    try {
        CaliberLabel::parse('big');
    } catch (EyewearException $e) {
        expect($e->errorCode())->toBe('caliber_invalid');
    }
});

// --- Laser marking ----------------------------------------------------------------------------------------------------------------------------

test('the temple strings follow the template and drop the segments that are empty', function (): void {
    $laser = new LaserMarkingFormatter;
    $context = $laser->context('Aurora Optical', 'Aurora', 'Glossy Black', 'C01', '52□18-145', 'MADE_IN_ITALY');

    expect($laser->render('{brand} | {model} | {color} | {caliber} | {ce} | UKCA | {origin}', $context))->toBe('Aurora Optical | Aurora | Glossy Black | 52□18-145 | CE | UKCA | Made in Italy')
        ->and($laser->render('{brand} | {model} | {color_code}', $context))->toBe('Aurora Optical | Aurora | C01')
        ->and($laser->render('{brand} | {ce} | {origin}', $laser->context('Aurora', 'M', 'C', 'C01', '52□18-145', 'OTHER')))->toBe('Aurora | CE')
        ->and($laser->render('{model} {color_code} | {filter}', $laser->context('B', 'Zen', 'C', 'C10', '55□17-145', 'SWISS_MADE', 'SUN_CAT_3', 3)))->toBe('Zen C10 | CAT 3');
});

// --- GS1 --------------------------------------------------------------------------------------------------------------------------------------

test('the EAN-13 carries a valid check digit and the UDI label is a GS1-128 element string', function (): void {
    $gs1 = new Gs1Codes;

    expect($gs1->checkDigit('400638133393'))->toBe(1)
        ->and($gs1->isValidEan13('4006381333931'))->toBeTrue()
        ->and($gs1->isValidEan13('4006381333932'))->toBeFalse()
        ->and($gs1->isValidEan13('12345'))->toBeFalse();

    $ean = $gs1->ean13('8051234', 1);
    expect($ean)->toStartWith('805123400001')->toHaveLength(13)->and($gs1->isValidEan13($ean))->toBeTrue()->and($gs1->gtin14($ean))->toBe('0'.$ean);

    $label = $gs1->udiLabel('0'.$ean, 'LOT1', '2027-03-05', 'SN9');
    expect($label['human_readable'])->toBe('(01)0'.$ean.'(11)270305(10)LOT1(21)SN9')
        ->and($label['data'])->toBe('010'.$ean.'11270305'.'10LOT1'.'21SN9')
        ->and($gs1->udiLabel('0'.$ean)['human_readable'])->toBe('(01)0'.$ean)
        ->and($gs1->hangTag('HT', 42))->toBe('HT00000042');
});

test('a GS1 prefix of the wrong length or an item reference that does not fit is refused', function (): void {
    $gs1 = new Gs1Codes;

    expect(fn () => $gs1->ean13('123', 1))->toThrow(EyewearException::class)
        ->and(fn () => $gs1->ean13('80512345', 123456))->toThrow(EyewearException::class)
        ->and($gs1->isValidEan13($gs1->ean13('80512345', 9999)))->toBeTrue();
});

// --- Bill of materials -------------------------------------------------------------------------------------------------------------------------

test('the most specific rule wins for the sheet and the finish while the other components accumulate', function (): void {
    $bom = new BomExplosionCalculator;
    $rules = [
        ewRule(['component_type' => 'ACETATE_SHEET', 'component_code' => 'A-GEN']),
        ewRule(['component_type' => 'ACETATE_SHEET', 'component_code' => 'A-C1', 'colorway_id' => 'c1']),
        ewRule(['component_type' => 'ACETATE_SHEET', 'component_code' => 'A-C1-K1', 'colorway_id' => 'c1', 'caliber_id' => 'k1']),
        ewRule(['component_code' => 'HINGE-A']),
        ewRule(['component_code' => 'HINGE-B', 'caliber_id' => 'k2']),
        ewRule(['component_type' => 'CASE', 'component_code' => 'CASE']),
    ];
    $codes = static fn (array $applicable): array => collect($applicable)->pluck('component_code')->sort()->values()->all();

    expect($codes($bom->applicable($rules, 'c1', 'k1')))->toBe(['A-C1-K1', 'CASE', 'HINGE-A'])
        ->and($codes($bom->applicable($rules, 'c1', 'k2')))->toBe(['A-C1', 'CASE', 'HINGE-A', 'HINGE-B'])
        ->and($codes($bom->applicable($rules, 'c2', 'k1')))->toBe(['A-GEN', 'CASE', 'HINGE-A']);
});

test('the sheet is divided by the nesting yield and the shortfall is the part the stock does not cover', function (): void {
    $bom = new BomExplosionCalculator;
    $rows = collect($bom->requirements([
        ewRule(['component_type' => 'ACETATE_SHEET', 'component_code' => 'A', 'thickness_mm' => '6.00', 'quantity_per_unit' => '0.0200', 'yield_factor' => '0.5000', 'unit' => 'SHEET', 'stock_on_hand' => 3]),
        ewRule(['component_code' => 'HINGE', 'quantity_per_unit' => 2, 'stock_on_hand' => 10]),
        ewRule(['component_type' => 'CASE', 'component_code' => 'CASE', 'quantity_per_unit' => 1]),
    ], 100))->keyBy('component_code');

    expect($rows['A']['required'])->toBe(4)->and($rows['A']['shortfall'])->toBe(1)->and($rows['A']['thickness_mm'])->toBe(6.0)
        ->and($rows['HINGE']['required'])->toBe(200)->and($rows['HINGE']['shortfall'])->toBe(190)
        ->and($rows['CASE']['required'])->toBe(100)->and($rows['CASE']['available'])->toBeNull()->and($rows['CASE']['shortfall'])->toBe(0);
});

// --- Scrap -----------------------------------------------------------------------------------------------------------------------------------

test('the start quantity covers the physiological scrap of every stage and the variance is measured above the expected scrap', function (): void {
    $scrap = new ScrapCalculator;

    expect($scrap->startQuantity(100, [10.0, 0.0]))->toBe(112)
        ->and($scrap->startQuantity(100, []))->toBe(100)
        ->and($scrap->scrapPercent(200, 5))->toBe(2.5)
        ->and($scrap->scrapPercent(0, 0))->toBe(0.0)
        ->and($scrap->variance(4.0, 2.5))->toBe(1.5)
        ->and($scrap->variance(1.0, 2.5))->toBe(0.0)
        ->and($scrap->isOverScrap(4.1, 2.5, 1.5))->toBeTrue()
        ->and($scrap->isOverScrap(3.9, 2.5, 1.5))->toBeFalse()
        ->and($scrap->eta(new DateTimeImmutable('2027-03-01'), [4, 3])->format('Y-m-d'))->toBe('2027-03-08');
});

// --- POP displays -----------------------------------------------------------------------------------------------------------------------------

test('a display is earned when every threshold of its rule is reached and the progress is the weakest one', function (): void {
    $pop = new PopDisplayEvaluator;
    $rules = [
        ['id' => 'a', 'code' => 'COUVETTE', 'display_type' => 'COUVETTE', 'min_quantity' => 12, 'min_amount' => null, 'min_distinct_models' => null, 'free_units' => 1],
        ['id' => 'b', 'code' => 'WINDOW', 'display_type' => 'WINDOW_DISPLAY', 'min_quantity' => 36, 'min_amount' => '3000.00', 'min_distinct_models' => 3, 'free_units' => 1],
    ];

    $result = collect($pop->evaluate($rules, 12, 600.0, 2))->keyBy('code');
    expect($result['COUVETTE']['earned'])->toBeTrue()->and($result['COUVETTE']['progress'])->toBe(1.0)
        ->and($result['WINDOW']['earned'])->toBeFalse()->and($result['WINDOW']['progress'])->toBe(0.2)
        ->and($result['WINDOW']['missing_quantity'])->toBe(24)->and($result['WINDOW']['missing_amount'])->toBe(2400.0)->and($result['WINDOW']['missing_models'])->toBe(1);
    expect($pop->evaluate($rules, 40, 3500.0, 3)[0]['earned'])->toBeTrue()
        ->and(collect($pop->evaluate($rules, 40, 3500.0, 3))->every(fn (array $row): bool => $row['earned']))->toBeTrue()
        ->and($pop->evaluate($rules, 12, 600.0, 2)[0]['code'])->toBe('COUVETTE');
});

// --- Sample bags ------------------------------------------------------------------------------------------------------------------------------

test('the reconciliation counts the pieces by position and values the missing ones in cents', function (): void {
    $items = [
        ['status' => 'RETURNED_GOOD', 'unit_price' => '100.00'], ['status' => 'RETURNED_GOOD', 'unit_price' => '100.00'],
        ['status' => 'RETURNED_OUTLET_SECOND_CHOICE', 'unit_price' => '90.00'], ['status' => 'SOLD_TO_OPTICIAN', 'unit_price' => '80.00'],
        ['status' => 'MISSING_UNACCOUNTED', 'unit_price' => '100.50'], ['status' => 'MISSING_UNACCOUNTED', 'unit_price' => '99.50'],
        ['status' => 'IN_CONSIGNMENT', 'unit_price' => '10.00'],
    ];

    $summary = (new SampleBagReconciler)->summarize($items);

    expect($summary['returned'])->toBe(3)->and($summary['outlet'])->toBe(1)->and($summary['missing'])->toBe(2)->and($summary['missing_cents'])->toBe(20000)
        ->and($summary['sold'])->toBe(1)->and($summary['open'])->toBe(1)->and($summary['counts']['GIFTED'])->toBe(0);
});

test('only a piece still in consignment can be moved to another position', function (): void {
    $reconciler = new SampleBagReconciler;
    $reconciler->assertCanResolve(BagItemStatus::IN_CONSIGNMENT, BagItemStatus::RETURNED_GOOD);

    expect(fn () => $reconciler->assertCanResolve(BagItemStatus::RETURNED_GOOD, BagItemStatus::GIFTED))->toThrow(EyewearException::class)
        ->and(fn () => $reconciler->assertCanResolve(BagItemStatus::IN_CONSIGNMENT, BagItemStatus::IN_CONSIGNMENT))->toThrow(EyewearException::class)
        ->and(BagItemStatus::RETURNED_OUTLET_SECOND_CHOICE->isReturned())->toBeTrue()
        ->and(BagItemStatus::SOLD_TO_OPTICIAN->isReturned())->toBeFalse();
});

// --- Enumerations ------------------------------------------------------------------------------------------------------------------------------

test('the stages are ordered along the subcontracting chain and the lenses know their filter category', function (): void {
    expect(ProductionStage::CNC_MILLING->order())->toBe(1)
        ->and(ProductionStage::LASER_MARKING_QC->order())->toBe(7)
        ->and(ProductionStage::SOLDERING->next())->toBe(ProductionStage::PLATING_COLORING)
        ->and(ProductionStage::LASER_MARKING_QC->next())->toBeNull()
        ->and(ProductionStage::TUMBLING->days())->toBe(3)
        ->and(ProductionStage::PLATING_COLORING->expectedScrapPercent())->toBe(4.0)
        ->and(LensType::SUN_CAT_4->filterCategory())->toBe(4)
        ->and(LensType::POLARIZED->filterCategory())->toBe(3)
        ->and(LensType::DEMO_LENS->filterCategory())->toBeNull()
        ->and(LensType::CR39->isSun())->toBeFalse()
        ->and(RegulatoryClass::PPE_SUNGLASSES_ISO12312->framework())->toBe(ComplianceFramework::PPE_2016_425)
        ->and(RegulatoryClass::MEDICAL_DEVICE_CLASS_I_MDR->standard())->toBe('ISO 12870')
        ->and(RegulatoryClass::PPE_SUNGLASSES_ISO12312->standard())->toBe('ISO 12312-1');
});
