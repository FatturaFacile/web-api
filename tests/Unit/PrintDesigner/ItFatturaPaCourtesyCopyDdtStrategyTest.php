<?php

declare(strict_types=1);

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Services\Compliance\ItFatturaPaCourtesyCopyDdtStrategy;
use Modules\PrintDesigner\Domain\Services\SystemTemplateCatalog;
use Modules\PrintDesigner\Domain\Support\ComplianceContext;
use Modules\PrintDesigner\Domain\Support\PageGeometry;
use Modules\PrintDesigner\Domain\Support\Violation;
use Modules\PrintDesigner\Domain\Support\ZoneSpec;

/**
 * @param  array<string, mixed>  $layout
 * @return list<string>
 */
function itCodes(DocumentType $type, array $layout, bool $courtesy): array
{
    $zones = $courtesy ? [new ZoneSpec(ZoneType::ITALIAN_COURTESY_FOOTER)] : [];
    $context = new ComplianceContext($type, PageGeometry::of(PageSize::A4, Orientation::PORTRAIT), $layout, $zones);

    return array_values(array_unique(array_map(
        static fn (Violation $violation): string => $violation->code,
        (new ItFatturaPaCourtesyCopyDdtStrategy)->check($context),
    )));
}

/**
 * @param  array<string, mixed>  $layout
 * @return array<string, mixed>
 */
function itWithout(array $layout, string $id): array
{
    $layout['elements'] = array_values(array_filter($layout['elements'], static fn (array $element): bool => ($element['id'] ?? '') !== $id));

    return $layout;
}

test('the system Italian invoice and delivery note are compliant', function (): void {
    expect(itCodes(DocumentType::INVOICE, SystemTemplateCatalog::italianInvoice(), true))->toBe([])
        ->and(itCodes(DocumentType::DELIVERY_NOTE_DDT, SystemTemplateCatalog::deliveryNote(), false))->toBe([]);
});

test('the strategy supports the courtesy footer zone and every delivery note', function (): void {
    $strategy = new ItFatturaPaCourtesyCopyDdtStrategy;
    $page = PageGeometry::of(PageSize::A4, Orientation::PORTRAIT);

    expect($strategy->supports(new ComplianceContext(DocumentType::INVOICE, $page, [], [new ZoneSpec(ZoneType::ITALIAN_COURTESY_FOOTER)])))->toBeTrue()
        ->and($strategy->supports(new ComplianceContext(DocumentType::DELIVERY_NOTE_DDT, $page, [])))->toBeTrue()
        ->and($strategy->supports(new ComplianceContext(DocumentType::INVOICE, $page, [])))->toBeFalse();
});

test('the courtesy disclaimer is mandatory', function (): void {
    $layout = itWithout(SystemTemplateCatalog::italianInvoice(), 'courtesy_footer');

    expect(itCodes(DocumentType::INVOICE, $layout, true))->toContain('courtesy_disclaimer_missing');
});

test('the disclaimer must sit inside the protected footer and repeat on every page', function (): void {
    $layout = SystemTemplateCatalog::italianInvoice();

    foreach ($layout['elements'] as $index => $element) {
        if (($element['id'] ?? '') === 'courtesy_footer') {
            $layout['elements'][$index]['y'] = 200;
            $layout['elements'][$index]['region'] = 'body';
            $layout['elements'][$index]['repeat'] = 'first';
        }
    }

    expect(itCodes(DocumentType::INVOICE, $layout, true))->toContain('courtesy_disclaimer_outside_zone', 'courtesy_disclaimer_not_repeated');
});

test('the literal legal text counts as the disclaimer', function (): void {
    $layout = SystemTemplateCatalog::italianInvoice();

    foreach ($layout['elements'] as $index => $element) {
        if (($element['id'] ?? '') === 'courtesy_footer') {
            $layout['elements'][$index]['content'] = '<p>'.ItFatturaPaCourtesyCopyDdtStrategy::DISCLAIMER.'</p>';
        }
    }

    expect(itCodes(DocumentType::INVOICE, $layout, true))->toBe([]);
});

test('the SDI code, the PEC, the notices and the VAT nature are mandatory', function (): void {
    $layout = itWithout(SystemTemplateCatalog::italianInvoice(), 'customer_sdi');
    $layout = itWithout($layout, 'split_notice');
    $codes = itCodes(DocumentType::INVOICE, $layout, true);

    expect($codes)->toContain('courtesy_field_missing');

    $noNatura = SystemTemplateCatalog::italianInvoice();

    foreach ($noNatura['elements'] as $index => $element) {
        if (($element['type'] ?? '') === 'table') {
            $noNatura['elements'][$index]['table']['columns'] = array_values(array_filter(
                $element['table']['columns'],
                static fn (array $column): bool => ! in_array($column['field'] ?? $column['key'] ?? '', ['Line.Natura', 'Vat.Natura'], true),
            ));
        }
    }

    expect(itCodes(DocumentType::INVOICE, $noNatura, true))->toContain('courtesy_natura_missing');
});

test('the delivery note requires the transport fields', function (): void {
    $layout = itWithout(SystemTemplateCatalog::deliveryNote(), 'transport_block');

    expect(itCodes(DocumentType::DELIVERY_NOTE_DDT, $layout, false))->toContain('ddt_field_missing');
});

test('the delivery note requires carrier, driver and recipient signature boxes', function (): void {
    $layout = itWithout(SystemTemplateCatalog::deliveryNote(), 'signature_driver');
    $layout = itWithout($layout, 'signature_recipient');

    $missing = array_map(
        static fn (Violation $violation): array => $violation->params,
        array_values(array_filter(
            (new ItFatturaPaCourtesyCopyDdtStrategy)->check(new ComplianceContext(
                DocumentType::DELIVERY_NOTE_DDT,
                PageGeometry::of(PageSize::A4, Orientation::PORTRAIT),
                $layout,
            )),
            static fn (Violation $violation): bool => $violation->code === 'ddt_signature_missing',
        )),
    );

    expect(array_column($missing, 'role'))->toBe(['driver', 'recipient']);
});
