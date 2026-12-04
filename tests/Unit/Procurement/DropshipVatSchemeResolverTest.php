<?php

declare(strict_types=1);

use Modules\Procurement\Enums\DropshipVatScheme;
use Modules\Procurement\Services\DropshipVatSchemeResolver;

dataset('dropship vat country combinations', [
    // buyer, supplier, customer, delivery, expected scheme
    'IT domestic' => ['IT', 'IT', 'IT', null, DropshipVatScheme::Domestic],
    'IT buyer, IT supplier, EU delivery (art. 58 c.1)' => ['IT', 'IT', 'DE', null, DropshipVatScheme::NationalTriangulation],
    'IT buyer, IT supplier, CH customer (export)' => ['IT', 'IT', 'CH', null, DropshipVatScheme::Export],
    'IT buyer, DE supplier, FR customer (triangular art. 58 c.2)' => ['IT', 'DE', 'FR', null, DropshipVatScheme::EuTriangulation],
    'IT buyer, DE supplier, IT customer (intra-EU acquisition)' => ['IT', 'DE', 'IT', null, DropshipVatScheme::IntraEuAcquisition],
    'IT buyer, DE supplier, DE customer (foreign domestic)' => ['IT', 'DE', 'DE', null, DropshipVatScheme::ForeignDomestic],
    'IT buyer, DE supplier, CH customer (export from the EU)' => ['IT', 'DE', 'CH', null, DropshipVatScheme::Export],
    'IT buyer, CH supplier, IT customer (import)' => ['IT', 'CH', 'IT', null, DropshipVatScheme::Import],
    'IT buyer, CH supplier, DE customer (import into another state)' => ['IT', 'CH', 'DE', null, DropshipVatScheme::Import],
    'IT buyer, CH supplier, CH customer (outside the territory)' => ['IT', 'CH', 'CH', null, DropshipVatScheme::OutOfScope],
    'DE buyer, DE supplier, FR customer (intra-EU supply)' => ['DE', 'DE', 'FR', null, DropshipVatScheme::IntraEuSupply],
    'CH domestic' => ['CH', 'CH', 'CH', null, DropshipVatScheme::Domestic],
    'CH buyer, DE supplier, CH customer (Swiss import)' => ['CH', 'DE', 'CH', null, DropshipVatScheme::Import],
    'CH buyer, CH supplier, IT customer (Swiss export)' => ['CH', 'CH', 'IT', null, DropshipVatScheme::Export],
    'CH buyer, DE supplier, IT customer (outside Swiss VAT)' => ['CH', 'DE', 'IT', null, DropshipVatScheme::OutOfScope],
    'delivery country wins over the customer country' => ['IT', 'DE', 'IT', 'FR', DropshipVatScheme::EuTriangulation],
]);

it('resolves the scheme of every country combination', function (string $buyer, string $supplier, string $customer, ?string $delivery, DropshipVatScheme $expected): void {
    $resolution = (new DropshipVatSchemeResolver)->resolve($buyer, $supplier, $customer, $delivery);

    expect($resolution->scheme)->toBe($expected);
})->with('dropship vat country combinations');

it('is case and whitespace insensitive on the country codes', function (): void {
    expect((new DropshipVatSchemeResolver)->resolve(' it', 'de ', 'fr')->scheme)->toBe(DropshipVatScheme::EuTriangulation);
});

it('annotates the Italian triangular operation with art. 58 c.2 and makes the customer liable', function (): void {
    $resolution = (new DropshipVatSchemeResolver)->resolve('IT', 'DE', 'FR');

    expect($resolution->annotationKeys)->toBe([
        'procurement.dropship.vat.annotation.triangular_art_58_c2_dl_331_93',
        'procurement.dropship.vat.annotation.customer_liable_art_141_dir',
    ])
        ->and($resolution->legalReference)->toBe('art. 58 c.2 DL 331/93')
        ->and($resolution->reverseChargeSale)->toBeTrue()
        ->and($resolution->reverseChargePurchase)->toBeFalse()
        ->and($resolution->zeroRatedSale)->toBeTrue()
        ->and($resolution->intrastatRequired)->toBeTrue()
        ->and($resolution->intrastatFlow)->toBe('dispatches');
});

it('annotates the national triangulation with art. 58 c.1 and art. 41', function (): void {
    $resolution = (new DropshipVatSchemeResolver)->resolve('IT', 'IT', 'AT');

    expect($resolution->annotationKeys)->toBe([
        'procurement.dropship.vat.annotation.art_58_c1_dl_331_93',
        'procurement.dropship.vat.annotation.art_41_dl_331_93',
    ])->and($resolution->legalReference)->toBe('art. 58 c.1 DL 331/93')
        ->and($resolution->intrastatFlow)->toBe('dispatches');
});

it('applies the reverse charge to the intra-EU acquisition and declares Intrastat arrivals', function (): void {
    $resolution = (new DropshipVatSchemeResolver)->resolve('IT', 'FR', 'IT');

    expect($resolution->reverseChargePurchase)->toBeTrue()
        ->and($resolution->reverseChargeSale)->toBeFalse()
        ->and($resolution->annotationKeys)->toBe(['procurement.dropship.vat.annotation.reverse_charge_art_46_dl_331_93'])
        ->and($resolution->intrastatRequired)->toBeTrue()
        ->and($resolution->intrastatFlow)->toBe('arrivals');
});

it('uses the Directive references for a buyer in another EU state', function (): void {
    $resolution = (new DropshipVatSchemeResolver)->resolve('DE', 'FR', 'ES');

    expect($resolution->scheme)->toBe(DropshipVatScheme::EuTriangulation)
        ->and($resolution->annotationKeys[0])->toBe('procurement.dropship.vat.annotation.triangular_art_141_dir')
        ->and($resolution->legalReference)->toBe('art. 141 Dir. 2006/112/EC');
});

it('zero-rates the export and charges import VAT at customs without Intrastat', function (): void {
    $export = (new DropshipVatSchemeResolver)->resolve('IT', 'IT', 'CH');
    $import = (new DropshipVatSchemeResolver)->resolve('IT', 'CH', 'IT');

    expect($export->zeroRatedSale)->toBeTrue()
        ->and($export->importVat)->toBeFalse()
        ->and($export->intrastatRequired)->toBeFalse()
        ->and($export->annotationKeys)->toBe(['procurement.dropship.vat.annotation.export_art_8_dpr_633_72'])
        ->and($import->importVat)->toBeTrue()
        ->and($import->zeroRatedSale)->toBeFalse()
        ->and($import->intrastatRequired)->toBeFalse()
        ->and($import->annotationKeys)->toBe(['procurement.dropship.vat.annotation.import_art_67_dpr_633_72']);
});

it('uses the Swiss statute for a Swiss buyer and never asks for Intrastat', function (): void {
    $export = (new DropshipVatSchemeResolver)->resolve('CH', 'CH', 'DE');
    $import = (new DropshipVatSchemeResolver)->resolve('CH', 'IT', 'CH');

    expect($export->annotationKeys)->toBe(['procurement.dropship.vat.annotation.export_art_23_mwstg'])
        ->and($export->legalReference)->toBe('art. 23 MWSTG')
        ->and($import->annotationKeys)->toBe(['procurement.dropship.vat.annotation.import_art_52_mwstg'])
        ->and($import->intrastatRequired)->toBeFalse();
});

it('asks for a foreign VAT registration when the supplier delivers inside its own state or the goods are imported into another state', function (): void {
    $resolver = new DropshipVatSchemeResolver;

    expect($resolver->resolve('IT', 'DE', 'DE')->requiresForeignRegistration)->toBeTrue()
        ->and($resolver->resolve('IT', 'CH', 'DE')->requiresForeignRegistration)->toBeTrue()
        ->and($resolver->resolve('IT', 'DE', 'FR')->requiresForeignRegistration)->toBeFalse();
});

it('flags a customer whose country differs from the delivery country', function (): void {
    expect((new DropshipVatSchemeResolver)->resolve('IT', 'IT', 'IT', 'CH')->customerCountryMismatch)->toBeTrue()
        ->and((new DropshipVatSchemeResolver)->resolve('IT', 'IT', 'IT')->customerCountryMismatch)->toBeFalse();
});

it('derives the flags of a forced scheme from the countries', function (): void {
    $resolution = (new DropshipVatSchemeResolver)->forScheme(DropshipVatScheme::IntraEuAcquisition, 'IT', 'DE', 'IT', 'IT');

    expect($resolution->scheme)->toBe(DropshipVatScheme::IntraEuAcquisition)
        ->and($resolution->reverseChargePurchase)->toBeTrue()
        ->and($resolution->toAttributes()['vat_scheme'])->toBe('intra_eu_acquisition');
});

it('lists the schemes it knows', function (): void {
    expect(DropshipVatScheme::values())->toContain('domestic', 'eu_triangulation', 'export', 'import', 'out_of_scope');
});
