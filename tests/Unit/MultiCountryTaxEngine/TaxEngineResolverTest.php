<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Database\Seeders\MultiCountryTaxEngineSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\MultiCountryTaxEngine\Services\PeppolEn16931GeneratorService;
use Modules\MultiCountryTaxEngine\Services\TaxEngineResolverService;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->seed(MultiCountryTaxEngineSeeder::class);
    // the VIES validation log is tenant-owned: resolve inside a tenant while the seeded catalogue stays global
    app(TenantContext::class)->setTenant(tfrTenant()['tenant']);
});

it('resolves Swiss MWST historical rate 7.7% in 2023 and 8.1% in 2024+ by supply date', function (): void {
    $resolver = app(TaxEngineResolverService::class);

    $res2023 = $resolver->resolve([
        'seller_country' => 'CH',
        'buyer_country' => 'CH',
        'buyer_type' => 'B2B',
        'product_category' => 'GOODS',
        'supply_date' => '2023-12-31',
        'net_amount' => 1000.00,
    ]);

    expect($res2023['regime'])->toBe('DOMESTIC')
        ->and($res2023['rate_percentage'])->toBe(7.7)
        ->and($res2023['tax_amount'])->toBe(77.0);

    $res2024 = $resolver->resolve([
        'seller_country' => 'CH',
        'buyer_country' => 'CH',
        'buyer_type' => 'B2B',
        'product_category' => 'GOODS',
        'supply_date' => '2024-01-01',
        'net_amount' => 1000.00,
    ]);

    expect($res2024['regime'])->toBe('DOMESTIC')
        ->and($res2024['rate_percentage'])->toBe(8.1)
        ->and($res2024['tax_amount'])->toBe(81.0);
});

it('resolves Italian PA Split Payment Art. 17-ter', function (): void {
    $resolver = app(TaxEngineResolverService::class);

    $res = $resolver->resolve([
        'seller_country' => 'IT',
        'buyer_country' => 'IT',
        'buyer_type' => 'PA',
        'product_category' => 'PHYSICAL_SERVICES',
        'supply_date' => '2026-06-15',
        'net_amount' => 500.00,
    ]);

    expect($res['regime'])->toBe('SPLIT_PAYMENT')
        ->and($res['rate_percentage'])->toBe(22.0)
        ->and($res['uncl5305_category_code'])->toBe('S');
});

it('resolves Intra-EU B2B Reverse Charge with valid VIES VAT', function (): void {
    $resolver = app(TaxEngineResolverService::class);

    $res = $resolver->resolve([
        'seller_country' => 'IT',
        'buyer_country' => 'DE',
        'buyer_type' => 'B2B',
        'product_category' => 'GOODS',
        'supply_date' => '2026-06-15',
        'net_amount' => 2000.00,
        'buyer_vat_number' => 'DE123456789',
    ]);

    expect($res['regime'])->toBe('INTRA_EU_B2B_RC')
        ->and($res['rate_percentage'])->toBe(0.0)
        ->and($res['uncl5305_category_code'])->toBe('AE')
        ->and($res['vatex_code'])->toBe('VATEX-EU-AE')
        ->and($res['natura_iva_code'])->toBe('N3.2');
});

it('resolves Intra-EU B2C OSS when EUR 10,000 threshold is exceeded', function (): void {
    $resolver = app(TaxEngineResolverService::class);

    $res = $resolver->resolve([
        'seller_country' => 'IT',
        'buyer_country' => 'DE',
        'buyer_type' => 'B2C',
        'product_category' => 'GOODS',
        'supply_date' => '2026-06-15',
        'net_amount' => 100.00,
        'eu_distance_sales_ytd_eur' => 12000.00,
    ]);

    expect($res['regime'])->toBe('OSS')
        ->and($res['applied_country'])->toBe('DE')
        ->and($res['rate_percentage'])->toBe(19.0);
});

it('resolves IOSS for Extra-EU to EU B2C goods <= EUR 150', function (): void {
    $resolver = app(TaxEngineResolverService::class);

    $res = $resolver->resolve([
        'seller_country' => 'CH',
        'buyer_country' => 'FR',
        'buyer_type' => 'B2C',
        'product_category' => 'GOODS',
        'supply_date' => '2026-06-15',
        'net_amount' => 120.00,
        'ioss_registered' => true,
    ]);

    expect($res['regime'])->toBe('IOSS')
        ->and($res['applied_country'])->toBe('FR')
        ->and($res['rate_percentage'])->toBe(20.0);
});

it('generates valid Peppol BIS 3.0 EN 16931 XML with UNCL5305 and VATEX', function (): void {
    $resolver = app(TaxEngineResolverService::class);
    $generator = app(PeppolEn16931GeneratorService::class);

    $res = $resolver->resolve([
        'seller_country' => 'IT',
        'buyer_country' => 'DE',
        'buyer_type' => 'B2B',
        'product_category' => 'GOODS',
        'supply_date' => '2026-06-15',
        'net_amount' => 1000.00,
        'buyer_vat_number' => 'DE123456789',
    ]);

    $peppol = $generator->generate(['invoice_number' => 'INV-2026-001', 'currency_code' => 'EUR'], $res);

    expect($peppol['xml'])->toContain('urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0')
        ->and($peppol['xml'])->toContain('<cbc:ID>AE</cbc:ID>')
        ->and($peppol['xml'])->toContain('<cbc:TaxExemptionReasonCode>VATEX-EU-AE</cbc:TaxExemptionReasonCode>')
        ->and(strlen($peppol['sha256_hash']))->toBe(64);
});
