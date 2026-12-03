<?php

declare(strict_types=1);

use App\Models\Tenant;
use Illuminate\Support\Carbon;
use Modules\Esterometro\Domain\Enums\SelfInvoiceDocumentType;
use Modules\Esterometro\Domain\Enums\TransactionNature;
use Modules\Esterometro\Exceptions\EsterometroException;
use Modules\Esterometro\Models\SelfInvoice;
use Modules\Esterometro\Models\SelfInvoiceLine;
use Modules\Esterometro\Services\SelfInvoiceDeadlineMonitorService;
use Modules\Esterometro\Services\SelfInvoiceFatturaPaXmlBuilder;

/**
 * @param  array<string, string|null>  $seat  overrides of the seat kept in the settings of the company
 */
function esterometroTenant(array $seat = []): Tenant
{
    return new Tenant([
        'name' => 'FatturaFacile Italia Srl',
        'vat_number' => 'IT12345678901',
        'fiscal_code' => '12345678901',
        'settings' => $seat + ['street' => 'Via Torino 10', 'postal_code' => '20123', 'city' => 'Milano', 'province' => 'MI'],
    ]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function esterometroSelfInvoice(SelfInvoiceDocumentType $type, array $overrides = []): SelfInvoice
{
    $selfInvoice = new SelfInvoice($overrides + [
        'document_type' => $type,
        'document_number' => 'AF-2026-00001',
        'fiscal_year' => 2026,
        'sequential_number' => 1,
        'integration_date' => Carbon::parse('2026-04-10'),
        'transmission_deadline_date' => Carbon::parse('2026-05-15'),
        'supplier_country_code' => 'DE',
        'supplier_region' => 'EU',
        'supplier_name' => 'CloudHosting GmbH',
        'supplier_vat_number' => 'DE998877665',
        'supplier_address' => ['street' => 'Alexanderplatz 1', 'city' => 'Berlin', 'postal_code' => '10178'],
        'original_invoice_number' => 'INV-DE-42',
        'original_invoice_date' => Carbon::parse('2026-04-05'),
        'taxable_amount_eur' => '1000.00',
        'vat_amount_eur' => '220.00',
        'gross_amount_eur' => '1220.00',
        'soggetto_emittente' => 'CC',
        'recipient_code' => '0000000',
        'sdi_progressive' => '00001',
    ]);

    $selfInvoice->setRelation('lines', collect([new SelfInvoiceLine([
        'line_number' => 1, 'description' => 'Hosting', 'quantity' => '1.00',
        'unit_price_eur' => '1000.0000', 'taxable_amount_eur' => '1000.00', 'vat_rate' => '22.00', 'vat_amount_eur' => '220.00',
    ])]));

    return $selfInvoice;
}

function esterometroXpath(string $xml): DOMXPath
{
    $dom = new DOMDocument;
    $dom->loadXML($xml);

    return new DOMXPath($dom);
}

it('writes the configured RegimeFiscale of the cedente instead of a hardcoded RF01', function (): void {
    config(['fiscal_it.self_invoice.supplier_regime' => 'RF18']);
    $xml = (new SelfInvoiceFatturaPaXmlBuilder)->build(esterometroSelfInvoice(SelfInvoiceDocumentType::TD17), esterometroTenant());

    expect(esterometroXpath($xml)->evaluate('string(//*[local-name()="CedentePrestatore"]//*[local-name()="RegimeFiscale"])'))->toBe('RF18');

    config(['fiscal_it.self_invoice.supplier_regime' => 'RF05']);
    $xml = (new SelfInvoiceFatturaPaXmlBuilder)->build(esterometroSelfInvoice(SelfInvoiceDocumentType::TD17), esterometroTenant());

    expect(esterometroXpath($xml)->evaluate('string(//*[local-name()="CedentePrestatore"]//*[local-name()="RegimeFiscale"])'))->toBe('RF05');
});

it('fails with a domain error when the supplier master data is missing instead of inventing it', function (array $override): void {
    $build = fn () => (new SelfInvoiceFatturaPaXmlBuilder)->build(esterometroSelfInvoice(SelfInvoiceDocumentType::TD17, $override), esterometroTenant());

    expect($build)->toThrow(EsterometroException::class);
})->with([
    'no tax id' => [['supplier_vat_number' => null, 'supplier_fiscal_code' => null]],
    'no street' => [['supplier_address' => ['city' => 'Berlin', 'postal_code' => '10178']]],
    'no city' => [['supplier_address' => ['street' => 'Alexanderplatz 1', 'postal_code' => '10178']]],
    'no postal code' => [['supplier_address' => ['street' => 'Alexanderplatz 1', 'city' => 'Berlin']]],
    'no address at all' => [['supplier_address' => null]],
]);

it('fails with a domain error when the company seat is incomplete', function (array $override): void {
    $build = fn () => (new SelfInvoiceFatturaPaXmlBuilder)->build(esterometroSelfInvoice(SelfInvoiceDocumentType::TD17), esterometroTenant($override));

    expect($build)->toThrow(EsterometroException::class);
})->with([
    'no street' => [['street' => null]],
    'no city' => [['city' => null]],
    'no postal code' => [['postal_code' => null]],
]);

it('replaces a foreign postal code with the configured placeholder and keeps a five-digit one', function (): void {
    config(['fiscal_it.foreign_postal_code' => '00000']);

    $foreign = (new SelfInvoiceFatturaPaXmlBuilder)->build(
        esterometroSelfInvoice(SelfInvoiceDocumentType::TD17, ['supplier_address' => ['street' => 'Bahnhofstrasse 1', 'city' => 'Zurich', 'postal_code' => '8001']]),
        esterometroTenant(),
    );
    $german = (new SelfInvoiceFatturaPaXmlBuilder)->build(esterometroSelfInvoice(SelfInvoiceDocumentType::TD17), esterometroTenant());

    $path = 'string(//*[local-name()="CedentePrestatore"]//*[local-name()="CAP"])';

    expect(esterometroXpath($foreign)->evaluate($path))->toBe('00000')
        ->and(esterometroXpath($german)->evaluate($path))->toBe('10178');
});

it('issues TD21 and TD27 with the company on both sides and without SoggettoEmittente', function (SelfInvoiceDocumentType $type): void {
    $selfInvoice = esterometroSelfInvoice($type, [
        'supplier_country_code' => 'IT', 'supplier_region' => 'IT', 'supplier_vat_number' => null, 'supplier_name' => 'ignored', 'supplier_address' => null,
    ]);

    $xpath = esterometroXpath((new SelfInvoiceFatturaPaXmlBuilder)->build($selfInvoice, esterometroTenant()));

    expect($xpath->evaluate('string(//*[local-name()="TipoDocumento"])'))->toBe($type->value)
        ->and($xpath->evaluate('count(//*[local-name()="SoggettoEmittente"])'))->toBe(0.0)
        ->and($xpath->evaluate('string(//*[local-name()="CedentePrestatore"]//*[local-name()="IdCodice"])'))->toBe('12345678901')
        ->and($xpath->evaluate('string(//*[local-name()="CessionarioCommittente"]//*[local-name()="IdCodice"])'))->toBe('12345678901')
        ->and($xpath->evaluate('string(//*[local-name()="CedentePrestatore"]//*[local-name()="Denominazione"])'))->toBe('FatturaFacile Italia Srl');
})->with([SelfInvoiceDocumentType::TD21, SelfInvoiceDocumentType::TD27]);

it('describes the TD21 and TD27 types and their VAT register effect', function (): void {
    expect(SelfInvoiceDocumentType::values())->toContain('TD21', 'TD27')
        ->and(SelfInvoiceDocumentType::TD21->isSameParty())->toBeTrue()
        ->and(SelfInvoiceDocumentType::TD27->isSameParty())->toBeTrue()
        ->and(SelfInvoiceDocumentType::TD17->isSameParty())->toBeFalse()
        ->and(SelfInvoiceDocumentType::TD21->defaultTransactionNature())->toBe(TransactionNature::Splafonamento)
        ->and(SelfInvoiceDocumentType::TD27->defaultTransactionNature())->toBe(TransactionNature::SelfConsumption)
        // Same party: output VAT only, never deductible.
        ->and(SelfInvoiceDocumentType::TD21->postsSalesRegisterEntry())->toBeTrue()
        ->and(SelfInvoiceDocumentType::TD21->postsPurchaseRegisterEntry())->toBeFalse()
        ->and(SelfInvoiceDocumentType::TD21->hasNonDeductibleVat())->toBeTrue()
        // Reverse charge integrations: both registers.
        ->and(SelfInvoiceDocumentType::TD17->postsSalesRegisterEntry())->toBeTrue()
        ->and(SelfInvoiceDocumentType::TD17->postsPurchaseRegisterEntry())->toBeTrue()
        // TD20: the tax is paid with the F24, so only the purchase register is written.
        ->and(SelfInvoiceDocumentType::TD20->postsSalesRegisterEntry())->toBeFalse()
        ->and(SelfInvoiceDocumentType::TD20->postsPurchaseRegisterEntry())->toBeTrue()
        // TD22/TD23 live in 89_BondedWarehouses and TD26 is a sale to a customer.
        ->and(SelfInvoiceDocumentType::tryFrom('TD22'))->toBeNull()
        ->and(SelfInvoiceDocumentType::tryFrom('TD26'))->toBeNull();
});

it('gives TD21 the 15th of the month after the splafonamento as deadline', function (): void {
    $deadline = (new SelfInvoiceDeadlineMonitorService)->computeTransmissionDeadline(SelfInvoiceDocumentType::TD21, Carbon::parse('2026-12-20'));

    expect($deadline->toDateString())->toBe('2027-01-15');
});
