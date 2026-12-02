<?php

declare(strict_types=1);

use Database\Seeders\Translations\SupplierQualificationFrontendTranslations;
use Modules\SupplierPortal\Enums\Criticality;
use Modules\SupplierPortal\Support\SupplierDocumentCatalogue;

const SQ_ITALIAN_CODES = ['DURC', 'VISURA_CAMERALE', 'ANTIMAFIA', 'DVR_POS', 'SOA', 'F24_RITENUTE_APPALTI', 'POLIZZA_RCT_RCO'];
const SQ_SWISS_CODES = ['UID_EXTRACT', 'HANDELSREGISTER_EXTRACT', 'SOCIAL_INSURANCE_CH', 'BETREIBUNGSAUSZUG', 'AVS_AI_IPG', 'SUVA_LAINF', 'LPP_PENSION', 'POSTING_DECLARATION', 'PROFESSIONAL_LIABILITY_CH'];
const SQ_GENERIC_CODES = ['INSURANCE_RC', 'ISO_9001', 'ISO_14001', 'ISO_45001'];

test('the catalogue holds every Italian, Swiss and generic document of the issue, with unique codes', function (): void {
    $templates = SupplierDocumentCatalogue::all();
    $byCountry = static fn (?string $country): array => array_column(array_filter($templates, static fn (array $template): bool => $template['country'] === $country), 'code');

    expect($byCountry('IT'))->toBe(SQ_ITALIAN_CODES)
        ->and($byCountry('CH'))->toBe(SQ_SWISS_CODES)
        ->and($byCountry(null))->toBe(SQ_GENERIC_CODES)
        ->and(SupplierDocumentCatalogue::codes())->toHaveCount(count(array_unique(SupplierDocumentCatalogue::codes())))
        ->and(SupplierDocumentCatalogue::find('DURC')['legal_reference'])->toContain('D.M. 30 January 2015')
        ->and(SupplierDocumentCatalogue::find('NOPE'))->toBeNull();
});

test('every template has a valid criticality, translation keys, legal reference, authority and descending alert steps', function (): void {
    foreach (SupplierDocumentCatalogue::all() as $template) {
        $steps = $template['alert_thresholds'];

        expect(Criticality::values())->toContain($template['criticality'])
            ->and($template['name'])->not->toBe('')
            ->and($template['name_key'])->toBe("SUPPLIER_QUALIFICATION.DOC.{$template['code']}.NAME")
            ->and($template['description_key'])->toBe("SUPPLIER_QUALIFICATION.DOC.{$template['code']}.DESCRIPTION")
            ->and($template['legal_reference'])->not->toBeEmpty()
            ->and($template['issuing_authority'])->not->toBeEmpty()
            ->and($template['alert_days'])->toBe($steps[0])
            ->and($steps)->toBe(array_values(array_unique($steps)))
            ->and($steps)->each->toBeGreaterThan(0)
            ->and(array_values(array_filter($steps, static fn (int $step): bool => $step !== 0)))->toBe($steps);

        $sorted = $steps;
        rsort($sorted);
        expect($steps)->toBe($sorted);

        if ($template['validity_days'] !== null) {
            expect($template['requires_expiry'])->toBeTrue();
        }
    }
});

test('only the documents every supplier of a country needs are blocking by default', function (): void {
    $blocking = array_column(array_filter(SupplierDocumentCatalogue::all(), static fn (array $template): bool => $template['criticality'] === 'BLOCKING'), 'code');
    sort($blocking);

    expect($blocking)->toBe(['AVS_AI_IPG', 'BETREIBUNGSAUSZUG', 'DURC', 'HANDELSREGISTER_EXTRACT', 'INSURANCE_RC', 'VISURA_CAMERALE']);

    // Blocking documents are mandatory for the onboarding too; the activity dependent ones are not.
    foreach (SupplierDocumentCatalogue::all() as $template) {
        if ($template['criticality'] === 'BLOCKING') {
            expect($template['is_mandatory'])->toBeTrue();
        }
    }

    foreach (['DVR_POS', 'SOA', 'F24_RITENUTE_APPALTI', 'POSTING_DECLARATION'] as $code) {
        expect(SupplierDocumentCatalogue::find($code)['is_mandatory'])->toBeFalse();
    }
});

test('the defaults stay compatible with the requirements created before the catalogue grew', function (): void {
    $durc = SupplierDocumentCatalogue::find('DURC');
    $iso = SupplierDocumentCatalogue::find('ISO_9001');
    $antimafia = SupplierDocumentCatalogue::find('ANTIMAFIA');

    expect($durc['validity_days'])->toBe(120)->and($durc['alert_days'])->toBe(30)->and($durc['alert_thresholds'])->toBe([30, 15, 7])
        ->and($iso['alert_days'])->toBe(60)->and($antimafia['alert_days'])->toBe(45);
});

test('every template has its name and description in the frontend dictionary, in the four locales', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $strings = SupplierQualificationFrontendTranslations::all($locale);

        foreach (SupplierDocumentCatalogue::all() as $template) {
            expect($strings)->toHaveKey($template['name_key'])->toHaveKey($template['description_key'])
                ->and($strings[$template['name_key']])->not->toBe('');
        }
    }
});
