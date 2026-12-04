<?php

declare(strict_types=1);

use Database\Seeders\Translations\SupplierMasterFrontendTranslations;
use Modules\SupplierMaster\Services\CertificationService;

test('Swiss suppliers must hold the debt enforcement register extract besides SUVA and liability insurance', function (): void {
    $required = config('supplier_master.document_types.CH.required');

    expect($required)->toContain('betreibungsauszug', 'suva_attestation', 'rc_insurance')
        ->and(config('supplier_master.document_types.IT.required'))->not->toContain('betreibungsauszug')
        ->and(config('supplier_master.default_validity_months.betreibungsauszug'))->toBe(3);
});

test('ISO management system certificates stay optional unless the tenant promotes them to mandatory', function (): void {
    expect(config('supplier_master.document_types.international.optional'))->toContain('iso_9001', 'iso_14001', 'iso_45001')
        ->and(config('supplier_master.document_types.international.required'))->toBe([]);

    $service = app(CertificationService::class);

    expect($service->requiredTypes('CH'))->not->toContain('iso_9001');

    config()->set('supplier_master.tenant_mandatory_types.iso_9001', true);

    expect($service->requiredTypes('CH'))->toContain('iso_9001')->not->toContain('iso_14001')
        ->and($service->requiredTypes('IT'))->toContain('durc', 'iso_9001');
});

test('the Betreibungsauszug expires three months after issue unless an expiry date is given', function (): void {
    $service = app(CertificationService::class);

    expect($service->defaultExpiry('betreibungsauszug', '2027-01-31'))->toBe('2027-04-30')
        ->and($service->defaultExpiry('betreibungsauszug', null))->toBeNull()
        ->and($service->defaultExpiry('suva_attestation', '2027-01-31'))->toBeNull();
});

test('every configured document type has a label in the four backend locales and the frontend dictionary', function (): void {
    $types = collect(config('supplier_master.document_types'))
        ->flatMap(static fn (array $set): array => [...$set['required'], ...$set['optional']])
        ->unique()
        ->values();

    foreach (['it', 'de', 'fr', 'en'] as $locale) {
        $labels = require base_path("lang/{$locale}/supplier_master.php");

        foreach ($types as $type) {
            expect($labels['document_type'])->toHaveKey($type);
        }

        $frontend = SupplierMasterFrontendTranslations::all($locale);

        foreach ($types as $type) {
            expect($frontend)->toHaveKey("supplier_master.docType.{$type}");
        }
    }
});
