<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Database\Seeders\Translations\SustainabilityCockpitFrontendTranslations;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Services\EsgPdfRenderer;
use Modules\Sustainability\Services\EsgXbrlRenderer;
use Modules\Sustainability\Support\ActivityCatalog;
use Modules\Sustainability\Support\DisclosureCatalog;
use Modules\Sustainability\Support\EsgTexts;
use Modules\Sustainability\Support\GhgCategory;
use Modules\Sustainability\Support\OfficialFactorLibrary;

/**
 * @return array<string, mixed>
 */
function esgSamplePayload(string $standard): array
{
    $metrics = array_fill_keys(array_keys(DisclosureCatalog::MetricUnits), null);
    $metrics['scope1_tco2e'] = '12.500';
    $metrics['scope2_location_tco2e'] = '20.000';
    $metrics['scope2_market_tco2e'] = '35.000';
    $metrics['scope3_tco2e'] = '60.250';
    $metrics['total_tco2e'] = '92.750';
    $metrics['headcount'] = 42;
    $metrics['whistleblowing_status'] = 'compliant';

    return [
        'standard' => $standard,
        'company' => 'Acme <Srl>',
        'period' => ['id' => 'p1', 'name' => 'FY 2027', 'year' => 2027, 'starts_on' => '2027-01-01', 'ends_on' => '2027-12-31', 'status' => 'verified', 'currency' => 'EUR', 'standard' => $standard],
        'footprint' => [
            'totals' => ['scope_1_tco2e' => '12.500', 'scope_2_location_tco2e' => '20.000', 'scope_2_market_tco2e' => '35.000', 'scope_3_tco2e' => '60.250', 'total_tco2e' => '92.750'],
            'categories' => [['category' => 'mobile_combustion', 'ghg_category' => 'MobileFleet', 'scope' => 1, 'tco2e' => '12.500', 'share_percent' => '13.48', 'records' => 3]],
            'verification' => ['records' => 3, 'verified_records' => 2, 'verified_share_percent' => '66.67'],
        ],
        'social' => null,
        'targets' => [],
        'factor_sources' => [['factor_code' => 'ISPRA-IT-IT-DIESEL', 'factor_version' => 1, 'factor_source' => 'ISPRA', 'records' => 3]],
        'metrics' => $metrics,
    ];
}

it('renders the XBRL instance of every standard with its taxonomy, context, units and only the facts the ERP holds', function (string $standard, string $prefix): void {
    $xml = (new EsgXbrlRenderer)->xml(esgSamplePayload($standard), 'tenant-1');
    $dom = new DOMDocument;

    expect($dom->loadXML($xml))->toBeTrue()
        ->and($xml)->toContain(DisclosureCatalog::taxonomy($standard)['entry_point'])
        ->and($xml)->toContain('<xbrli:startDate>2027-01-01</xbrli:startDate>')
        ->and($xml)->toContain('GrossScope1GreenhouseGasEmissions')
        ->and($xml)->toContain('>12.500<')
        ->and($xml)->toContain('GrossMarketBasedScope2GreenhouseGasEmissions')
        ->and($xml)->not->toContain('GenderPayGap')
        ->and($xml)->toContain($prefix.':')
        ->and($dom->getElementsByTagNameNS('http://www.xbrl.org/2003/instance', 'context')->length)->toBe(1);
})->with([
    'VSME' => [EsgReportingPeriod::StandardEfragVsme, 'vsme'],
    'ESRS' => [EsgReportingPeriod::StandardCsrdEsrs, 'esrs'],
    'Swiss CO' => [EsgReportingPeriod::StandardSwissCo, 'ch964a'],
]);

it('renders the PDF report html for each standard in every locale from the seeded dictionary', function (string $standard, string $locale): void {
    $html = (new EsgPdfRenderer)->html(esgSamplePayload($standard), $locale, CarbonImmutable::parse('2028-01-10 10:00:00'));

    expect($html)->toContain(e(EsgTexts::get('esgApi.report.title.'.$standard, $locale)))
        ->and($html)->toContain('Acme &lt;Srl&gt;')
        ->and($html)->toContain('12.5')
        ->and($html)->not->toContain('esgApi.');
})->with([
    ['EFRAG_VSME', 'en'],
    ['EU_CSRD_ESRS', 'it'],
    ['CH_CO_964a_TCFD', 'de'],
    ['EFRAG_VSME', 'fr'],
]);

it('keeps the four locales of the cockpit dictionary in step and free of empty texts', function (): void {
    $keys = array_keys(SustainabilityCockpitFrontendTranslations::definitions());

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = SustainabilityCockpitFrontendTranslations::all($locale);
        expect(array_keys($texts))->toBe($keys);

        foreach ($texts as $key => $text) {
            expect(trim($text))->not->toBe('', "empty {$locale} text for {$key}");
        }
    }
});

it('has a dictionary entry for every metric, section, scope, status and GHG category the reports use', function (): void {
    $texts = SustainabilityCockpitFrontendTranslations::all('en');

    foreach (EsgReportingPeriod::Standards as $standard) {
        foreach (DisclosureCatalog::sections($standard) as $section) {
            expect($texts)->toHaveKey($section['title']);

            foreach ($section['metrics'] as $metric) {
                expect($texts)->toHaveKey('esgApi.metric.'.$metric)
                    ->and($texts)->toHaveKey('esgApi.unit.'.DisclosureCatalog::MetricUnits[$metric])
                    ->and(DisclosureCatalog::Concepts)->toHaveKey($metric);
            }
        }
    }

    foreach (GhgCategory::ScopeCodes as $scope) {
        expect($texts)->toHaveKey('esgApi.scope.'.$scope);
    }

    foreach (EsgReportingPeriod::Statuses as $status) {
        expect($texts)->toHaveKey('esgApi.status.'.$status);
    }

    foreach (ActivityCatalog::Scope3Categories as $category) {
        expect($texts)->toHaveKey('esgApi.ghg.'.GhgCategory::codeOf($category));
    }
});

it('offers reference factors for every database with unique codes and valid catalog units', function (): void {
    $entries = OfficialFactorLibrary::entries();
    $codes = array_column($entries, 'code');

    expect($codes)->toBe(array_values(array_unique($codes)))
        ->and(array_values(array_unique(array_column($entries, 'database'))))->toEqualCanonicalizing(OfficialFactorLibrary::Databases);

    foreach ($entries as $entry) {
        expect(ActivityCatalog::allows($entry['type'], $entry['unit']))->toBeTrue("{$entry['code']} unit")
            ->and(strlen($entry['code']))->toBeLessThanOrEqual(60);
    }

    $residual = array_filter($entries, static fn (array $entry): bool => $entry['type'] === 'electricity_grid' && $entry['market'] !== null);
    expect($residual)->not->toBeEmpty();
});
