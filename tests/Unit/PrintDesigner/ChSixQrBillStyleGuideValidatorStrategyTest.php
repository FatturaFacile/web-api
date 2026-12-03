<?php

declare(strict_types=1);

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Services\Compliance\ChSixQrBillStyleGuideValidatorStrategy;
use Modules\PrintDesigner\Domain\Services\SystemTemplateCatalog;
use Modules\PrintDesigner\Domain\Support\ComplianceContext;
use Modules\PrintDesigner\Domain\Support\PageGeometry;
use Modules\PrintDesigner\Domain\Support\Violation;
use Modules\PrintDesigner\Domain\Support\ZoneSpec;

/**
 * @param  array<string, mixed>  $layout
 * @return list<Violation>
 */
function sixCheck(array $layout, ?PageGeometry $page = null, bool $scissors = true): array
{
    $context = new ComplianceContext(
        DocumentType::INVOICE,
        $page ?? PageGeometry::of(PageSize::A4, Orientation::PORTRAIT),
        $layout,
        [new ZoneSpec(ZoneType::SWISS_QR_BILL, 'Liberation Sans', $scissors)],
    );

    return (new ChSixQrBillStyleGuideValidatorStrategy)->check($context);
}

/**
 * @param  array<string, mixed>  $layout
 * @return array<string, mixed>
 */
function withBill(array $layout, callable $change): array
{
    foreach ($layout['elements'] as $index => $element) {
        if ($element['type'] === 'swiss_qr_bill') {
            $layout['elements'][$index] = $change($element);
        }
    }

    return $layout;
}

/**
 * @param  list<Violation>  $violations
 * @return list<string>
 */
function sixCodes(array $violations): array
{
    return array_values(array_unique(array_map(static fn (Violation $violation): string => $violation->code, $violations)));
}

test('the system Swiss invoice satisfies the SIX style guide', function (): void {
    expect(sixCheck(SystemTemplateCatalog::swissInvoice()))->toBe([]);
});

test('the strategy supports only templates with the Swiss payment part zone', function (): void {
    $strategy = new ChSixQrBillStyleGuideValidatorStrategy;
    $page = PageGeometry::of(PageSize::A4, Orientation::PORTRAIT);

    expect($strategy->supports(new ComplianceContext(DocumentType::INVOICE, $page, [], [new ZoneSpec(ZoneType::SWISS_QR_BILL)])))->toBeTrue()
        ->and($strategy->supports(new ComplianceContext(DocumentType::INVOICE, $page, [], [new ZoneSpec(ZoneType::ITALIAN_COURTESY_FOOTER)])))->toBeFalse()
        ->and($strategy->supports(new ComplianceContext(DocumentType::INVOICE, $page, [])))->toBeFalse();
});

test('the payment part must be 210 x 105 mm at the bottom of the sheet', function (): void {
    $layout = withBill(SystemTemplateCatalog::swissInvoice(), static fn (array $bill): array => ['y' => 180, 'height' => 117] + $bill);
    $violations = sixCheck($layout);

    expect(sixCodes($violations))->toContain('qr_bill_zone_geometry');

    $geometry = array_values(array_filter($violations, static fn (Violation $violation): bool => $violation->code === 'qr_bill_zone_geometry'))[0];
    expect($geometry->y)->toBe(180.0)->and($geometry->bottom)->toBe(297.0)->and($geometry->limit)->toBe(192.0);
});

test('the receipt is 62 x 105 mm and the payment section 148 x 105 mm', function (): void {
    $receipt = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill): array {
        $bill['qr_bill']['receipt']['width'] = 60;

        return $bill;
    });
    $payment = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill): array {
        $bill['qr_bill']['payment']['height'] = 100;

        return $bill;
    });

    expect(sixCodes(sixCheck($receipt)))->toBe(['qr_bill_receipt_dimensions'])
        ->and(sixCodes(sixCheck($payment)))->toBe(['qr_bill_payment_dimensions']);
});

test('the Swiss QR code is 46 x 46 mm with a 7 x 7 mm Swiss cross', function (): void {
    $qr = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill): array {
        $bill['qr_bill']['qr']['size'] = 40;

        return $bill;
    });
    $cross = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill): array {
        $bill['qr_bill']['qr']['cross'] = 5;

        return $bill;
    });

    expect(sixCodes(sixCheck($qr)))->toBe(['qr_bill_qr_size'])
        ->and(sixCodes(sixCheck($cross)))->toBe(['qr_bill_cross_size']);
});

test('only Liberation Sans, Arial and Helvetica are allowed in the payment part', function (): void {
    foreach (['Liberation Sans', 'Arial', 'Helvetica'] as $font) {
        $layout = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill) use ($font): array {
            $bill['qr_bill']['font_family'] = $font;

            return $bill;
        });
        $context = new ComplianceContext(DocumentType::INVOICE, PageGeometry::of(PageSize::A4, Orientation::PORTRAIT), $layout, [new ZoneSpec(ZoneType::SWISS_QR_BILL, $font)]);

        expect((new ChSixQrBillStyleGuideValidatorStrategy)->check($context))->toBe([]);
    }

    $times = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill): array {
        $bill['qr_bill']['font_family'] = 'Times New Roman';

        return $bill;
    });

    expect(sixCodes(sixCheck($times)))->toBe(['qr_bill_font_not_allowed']);
});

test('the font sizes follow the guide: title 11 pt, headings 6 to 8 pt, values 8 to 10 pt, receipt at least 6 pt and payment section at least 8 pt', function (): void {
    $cases = [
        'title_pt' => 10,
        'receipt_heading_pt' => 5,
        'receipt_value_pt' => 11,
        'payment_heading_pt' => 6,
        'payment_value_pt' => 7,
    ];

    foreach ($cases as $field => $size) {
        $layout = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill) use ($field, $size): array {
            $bill['qr_bill']['qr_bill_placeholder'] = null;
            unset($bill['qr_bill']['qr_bill_placeholder']);
            $bill['qr_bill'][$field] = $size;

            return $bill;
        });
        $violations = sixCheck($layout);

        expect(sixCodes($violations))->toBe(['qr_bill_font_size'], $field)
            ->and($violations[0]->params['field'])->toBe($field);
    }
});

test('every mandatory payment part field is required and the reference type is checked', function (): void {
    foreach (ChSixQrBillStyleGuideValidatorStrategy::REQUIRED_FIELDS as $field) {
        $layout = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill) use ($field): array {
            $bill['qr_bill']['fields'] = array_values(array_diff($bill['qr_bill']['fields'], [$field]));

            return $bill;
        });
        $violations = sixCheck($layout);

        expect(sixCodes($violations))->toBe(['qr_bill_field_missing'])->and($violations[0]->params['field'])->toBe($field);
    }

    $reference = withBill(SystemTemplateCatalog::swissInvoice(), static function (array $bill): array {
        $bill['qr_bill']['reference_type'] = 'XYZ';

        return $bill;
    });

    expect(sixCodes(sixCheck($reference)))->toBe(['qr_bill_reference_type']);
});

test('an element that reaches into the bottom 105 mm is rejected with the exact millimetre coordinates', function (): void {
    $layout = SystemTemplateCatalog::swissInvoice();
    $layout['elements'][] = [
        'id' => 'intruder', 'type' => 'text', 'x' => 20, 'y' => 185, 'width' => 80, 'height' => 12, 'content' => 'Too low', 'style' => ['font_size_pt' => 10],
    ];

    $violations = sixCheck($layout);
    $intrusion = array_values(array_filter($violations, static fn (Violation $violation): bool => $violation->code === 'element_intrudes_qr_zone'));

    expect($intrusion)->toHaveCount(1)
        ->and($intrusion[0]->elementId)->toBe('intruder')
        ->and($intrusion[0]->x)->toBe(20.0)
        ->and($intrusion[0]->y)->toBe(185.0)
        ->and($intrusion[0]->bottom)->toBe(197.0)
        ->and($intrusion[0]->limit)->toBe(192.0)
        ->and($intrusion[0]->toArray()['message_key'])->toBe('PRINTD.VIOLATION.element_intrudes_qr_zone');
});

test('a repeated footer on the last page is an intrusion too, an element ending exactly at 192 mm is not', function (): void {
    $footer = SystemTemplateCatalog::swissInvoice();
    $footer['elements'][] = ['id' => 'footer', 'type' => 'text', 'x' => 15, 'y' => 280, 'width' => 180, 'height' => 10, 'region' => 'footer', 'repeat' => 'all', 'content' => 'Footer'];
    $exact = SystemTemplateCatalog::swissInvoice();
    $exact['elements'][] = ['id' => 'exact', 'type' => 'text', 'x' => 15, 'y' => 182, 'width' => 80, 'height' => 10, 'content' => 'Fits'];

    expect(sixCodes(sixCheck($footer)))->toBe(['element_intrudes_qr_zone'])
        ->and(sixCheck($exact))->toBe([]);
});

test('a missing or duplicated payment part element is reported', function (): void {
    $without = SystemTemplateCatalog::swissInvoice();
    $without['elements'] = array_values(array_filter($without['elements'], static fn (array $element): bool => $element['type'] !== 'swiss_qr_bill'));
    $twice = SystemTemplateCatalog::swissInvoice();
    $twice['elements'][] = array_values(array_filter($twice['elements'], static fn (array $element): bool => $element['type'] === 'swiss_qr_bill'))[0];
    $twice['elements'][array_key_last($twice['elements'])]['id'] = 'qr_bill_2';

    expect(sixCodes(sixCheck($without)))->toBe(['qr_bill_element_missing'])
        ->and(sixCodes(sixCheck($twice)))->toContain('qr_bill_element_duplicate');
});

test('the Swiss payment part is only defined for a portrait A4 sheet', function (): void {
    $landscape = sixCheck(SystemTemplateCatalog::swissInvoice(), PageGeometry::of(PageSize::A4, Orientation::LANDSCAPE));
    $a5 = sixCheck(SystemTemplateCatalog::swissInvoice(), PageGeometry::of(PageSize::A5, Orientation::PORTRAIT));

    expect(sixCodes($landscape))->toBe(['qr_bill_requires_a4_portrait'])->and(sixCodes($a5))->toBe(['qr_bill_requires_a4_portrait']);
});

test('a scissors line that differs from the zone setting is only a warning', function (): void {
    $violations = sixCheck(SystemTemplateCatalog::swissInvoice(), null, false);

    expect(sixCodes($violations))->toBe(['qr_bill_perforation_mismatch'])
        ->and($violations[0]->severity)->toBe(Violation::WARNING)
        ->and($violations[0]->isError())->toBeFalse();
});
