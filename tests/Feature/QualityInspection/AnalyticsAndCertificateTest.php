<?php

declare(strict_types=1);

use Database\Seeders\Translations\QualityInspectionFrontendTranslations;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\QualityInspection\Models\QiCertificate;

require_once __DIR__.'/QualityInspectionSupport.php';

uses(RefreshDatabase::class);

/**
 * Seeds the certificate texts (group QI) of the four languages, as the frontend dictionary seeder does.
 */
function qiSeedCertificateTexts(): void
{
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        foreach (QualityInspectionFrontendTranslations::all($locale) as $key => $value) {
            DB::table('translations')->insert([
                'tenant_id' => null, 'locale' => $locale, 'group' => explode('.', $key, 2)[0], 'key' => $key, 'value' => $value,
                'is_locked' => false, 'created_at' => now(), 'updated_at' => now(),
            ]);
        }
    }
}

/**
 * Completes one inspection of three samples per lot with the given diameters (the visual check passes).
 *
 * @param  list<float>  $diameters
 */
function qiCompleteInspection(object $test, array $plan, string $productId, string $lotCode, array $diameters): array
{
    $inspection = qiOpenInspection($test, $plan, $productId, count($diameters), ['lot_code' => $lotCode]);

    return $test->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => qiMeasurements($plan, $diameters), 'complete' => true])->assertOk()->json('data');
}

test('the SPC chart groups the measurements of each lot, draws the control limits and computes Cp and Cpk', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);

    foreach ([['A', [10.0, 10.02, 9.98]], ['B', [10.01, 10.03, 9.99]], ['C', [9.99, 10.0, 10.01]], ['D', [10.02, 10.0, 10.04]]] as $index => [$lot, $values]) {
        $this->travelTo(now()->addMinutes($index * 10));
        qiCompleteInspection($this, $plan, (string) $product->id, $lot, $values);
    }

    $chart = $this->getJson(QI_API.'/spc-charts?parameter_id='.$plan['parameters'][0]['id'])->assertOk()->json('data');

    expect($chart['subgroup_count'])->toBe(4)
        ->and($chart['sample_count'])->toBe(12)
        ->and($chart['points'])->toHaveCount(4)
        ->and($chart['points'][0]['lot_code'])->toBe('A')
        ->and($chart['parameter']['lsl'])->toBe(9.9)
        ->and($chart['parameter']['usl'])->toBe(10.1)
        ->and($chart['parameter']['nominal'])->toBe(10.0)
        ->and($chart['ucl'])->toBeGreaterThan($chart['center_line'])
        ->and($chart['lcl'])->toBeLessThan($chart['center_line'])
        ->and($chart['cp'])->toBeGreaterThan(1.0)
        ->and($chart['cpk'])->toBeGreaterThan(1.0)
        ->and($chart['out_of_spec_pct'])->toBe(0.0);
});

test('the SPC chart refuses a parameter that is not quantitative and needs a parameter of the company', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);

    $this->getJson(QI_API.'/spc-charts?parameter_id='.$plan['parameters'][1]['id'])->assertStatus(422)->assertJsonPath('code', 'parameter_not_quantitative');
    $this->getJson(QI_API.'/spc-charts')->assertStatus(422);
    $this->getJson(QI_API.'/spc-charts?parameter_id=00000000-0000-4000-8000-000000000000')->assertStatus(422);
});

test('the COPQ analytics add the costs by severity, source, disposition and period and report the dashboard KPIs', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);

    qiCompleteInspection($this, $plan, (string) $product->id, 'OK-1', [10.0, 10.01, 9.99]);
    qiCompleteInspection($this, $plan, (string) $product->id, 'BAD-1', [10.0, 10.5, 9.99]);

    $scrapped = qiOpenNcr($this, ['severity' => 'major', 'quantity' => 10, 'unit_cost' => 10]);
    $this->postJson(QI_API.'/ncrs/'.$scrapped['id'].'/disposition', ['disposition' => 'scrap', 'admin_cost' => 20])->assertOk();
    $rework = qiOpenNcr($this, ['severity' => 'minor', 'source_type' => 'internal_production']);
    $this->postJson(QI_API.'/ncrs/'.$rework['id'].'/disposition', ['disposition' => 'rework', 'rework_labor_cost' => 80, 'rework_material_cost' => 20])->assertOk();

    $copq = $this->getJson(QI_API.'/copq-analytics')->assertOk()->json('data');

    expect($copq['kpis']['total_copq'])->toBe(220.0)
        ->and($copq['kpis']['first_pass_yield_pct'])->toBe(50.0)
        ->and($copq['kpis']['inspections_completed'])->toBe(2)
        ->and($copq['kpis']['open_ncrs'])->toBe(3)
        ->and($copq['breakdown'])->toBe(['scrap' => 100.0, 'rework' => 100.0, 'administrative' => 20.0, 'return' => 0.0])
        ->and(collect($copq['by_severity'])->firstWhere('key', 'major')['total_copq'])->toBe(120.0)
        ->and(collect($copq['by_source_type'])->firstWhere('key', 'internal_production')['total_copq'])->toBe(100.0)
        ->and(collect($copq['by_disposition'])->firstWhere('key', 'scrap')['count'])->toBe(1)
        ->and($copq['by_period'][0]['key'])->toBe(now()->format('Y-m'));

    $this->getJson(QI_API.'/copq-analytics?from='.now()->addDay()->toDateString())->assertOk()->assertJsonPath('data.kpis.total_copq', 0.0);
});

test('a certificate is generated in the language asked from a released inspection, stored and downloadable', function (): void {
    Storage::fake(config('filesystems.private_disk', config('filesystems.default', 'local')));
    $gateway = qiSetUp($this);
    qiSeedCertificateTexts();
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $inspection = qiCompleteInspection($this, $plan, (string) $product->id, 'LOT-77', [10.0, 10.02, 9.98]);

    $certificate = $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/certificates', ['locale' => 'de-CH', 'certificate_type' => '3.1'])
        ->assertCreated()->json('data');

    expect($certificate['number'])->toMatch('/^COA-\d{4}-0001$/')
        ->and($certificate['locale'])->toBe('de')
        ->and($certificate['certificate_type'])->toBe('3.1')
        ->and($certificate['file_size'])->toBeGreaterThan(500);

    $download = $this->get(QI_API.'/certificates/'.$certificate['id'].'/download')->assertOk();

    expect($download->headers->get('Content-Type'))->toContain('application/pdf')
        ->and(substr((string) $download->getContent(), 0, 4))->toBe('%PDF');

    $this->getJson(QI_API.'/inspections/'.$inspection['id'].'/certificates')->assertOk()->assertJsonCount(1, 'data');
    expect(QiCertificate::query()->count())->toBe(1)->and($gateway->called('attach'))->toBe(0);
});

test('the 2.1 declaration is generated in every supported language and the -CH and -IT variants share the language', function (): void {
    Storage::fake(config('filesystems.private_disk', config('filesystems.default', 'local')));
    $gateway = qiSetUp($this);
    qiSeedCertificateTexts();
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $inspection = qiCompleteInspection($this, $plan, (string) $product->id, 'LOT-78', [10.0, 10.02, 9.98]);
    foreach (['fr-CH', 'it-IT', 'en'] as $locale) {
        $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/certificates', ['locale' => $locale, 'certificate_type' => '2.1'])->assertCreated()->assertJsonPath('data.certificate_type', '2.1');
    }

    expect(QiCertificate::query()->pluck('locale')->sort()->values()->all())->toBe(['en', 'fr', 'it'])
        ->and($gateway->called('attach'))->toBe(0);
});

test('a certificate needs a completed inspection that passed and a supported type and language', function (): void {
    qiSetUp($this);
    qiSeedCertificateTexts();
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $open = qiOpenInspection($this, $plan, (string) $product->id, 1);

    $this->postJson(QI_API.'/inspections/'.$open['id'].'/certificates', ['locale' => 'en'])->assertStatus(422)->assertJsonPath('code', 'inspection_not_released');
    $this->postJson(QI_API.'/inspections/'.$open['id'].'/certificates', ['locale' => 'es'])->assertStatus(422);
    $this->postJson(QI_API.'/inspections/'.$open['id'].'/certificates', ['locale' => 'en', 'certificate_type' => '3.2'])->assertStatus(422);

    $failed = qiCompleteInspection($this, $plan, (string) $product->id, 'BAD', [10.5]);
    $this->postJson(QI_API.'/inspections/'.$failed['id'].'/certificates', ['locale' => 'en'])->assertStatus(422)->assertJsonPath('code', 'inspection_not_released');
});
