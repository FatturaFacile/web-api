<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Database\Seeders\EyewearReferenceSeeder;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const EW_API = '/api/v1/eyewear';

/**
 * Builders of the eyewear tests (Mod 378): an Italian company, a member signed in with a role, the standard POP rules and models,
 * colorways, calibers, variants, bill of materials rules and workshops created through the API. The clock stands on Monday 1 March 2027.
 */
function ewSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-03-01 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Occhialeria '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Occhialeria Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Occhialeria', 'legal_name' => 'Altra Occhialeria Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new EyewearReferenceSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ewModelPayload(array $overrides = []): array
{
    return array_merge([
        'code' => 'AUR-01', 'name' => 'Aurora', 'brand' => 'Demo Eyewear', 'collection' => 'FW 2027',
        'regulatory_class' => 'MEDICAL_DEVICE_CLASS_I_MDR', 'material' => 'CELLULOSE_ACETATE', 'basic_udi_di' => 'BUDI-AUR-01',
        'country_of_origin' => 'MADE_IN_ITALY',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ewModel(object $test, array $overrides = []): array
{
    return (array) $test->postJson(EW_API.'/models', ewModelPayload($overrides))->assertCreated()->json('data');
}

function ewCaliber(object $test, string $modelId, string $label): string
{
    return (string) $test->postJson(EW_API.'/models/'.$modelId.'/calibers', ['label' => $label])->assertCreated()->json('data.id');
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ewColorway(object $test, string $modelId, string $code, string $name, array $overrides = []): string
{
    return (string) $test->postJson(EW_API.'/models/'.$modelId.'/colorways', array_merge(['code' => $code, 'name' => $name], $overrides))->assertCreated()->json('data.id');
}

/**
 * A model with two colorways (C01 glossy black, C02 havana tortoise), two calibers and the generated variant matrix.
 *
 * @param  array<string, mixed>  $modelOverrides
 * @param  list<string>|null  $lenses
 * @return array{model: string, colorways: array<string, string>, calibers: array<string, string>, variants: list<array<string, mixed>>}
 */
function ewCatalog(object $test, array $modelOverrides = [], ?array $lenses = null): array
{
    $model = ewModel($test, $modelOverrides);
    $modelId = (string) $model['id'];
    $colorways = [
        'C01' => ewColorway($test, $modelId, 'C01', 'Glossy Black', ['front_image_url' => 'https://cdn.example.com/c01-front.jpg', 'three_quarter_image_url' => 'https://cdn.example.com/c01-34.jpg']),
        'C02' => ewColorway($test, $modelId, 'C02', 'Havana Tortoise'),
    ];
    $calibers = ['52□18-145' => ewCaliber($test, $modelId, '52□18-145'), '54□17-145' => ewCaliber($test, $modelId, '54□17-145')];
    $payload = $lenses === null ? [] : ['lens_types' => $lenses];
    $variants = (array) $test->postJson(EW_API.'/models/'.$modelId.'/variants/generate', $payload + ['unit_price' => 100])->assertCreated()->json('data.variants');

    return ['model' => $modelId, 'colorways' => $colorways, 'calibers' => $calibers, 'variants' => $variants];
}

/**
 * @param  array<string, mixed>  $variants  the variants of ewCatalog()
 * @return array<string, mixed>
 */
function ewVariant(array $variants, string $colorwayCode, string $caliberLabel, ?string $lens = null): array
{
    foreach ($variants as $variant) {
        if ($variant['colorway_code'] === $colorwayCode && $variant['caliber_label'] === $caliberLabel && ($lens === null || $variant['lens_type'] === $lens)) {
            return $variant;
        }
    }

    throw new RuntimeException('Variant not found in the matrix.');
}

/**
 * @param  array<string, mixed>  $payload
 */
function ewVariantUpdate(object $test, string $id, array $payload): void
{
    $test->putJson(EW_API.'/variants/'.$id, $payload)->assertOk();
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ewBomRule(object $test, string $modelId, array $overrides): string
{
    return (string) $test->postJson(EW_API.'/models/'.$modelId.'/bom-rules', array_merge(['quantity_per_unit' => 1], $overrides))->assertCreated()->json('data.id');
}

/**
 * Acetate sheet mapped to the colorway C01 plus a hinge and a case for every colorway, with plenty of stock.
 *
 * @param  array<string, string>  $colorways
 */
function ewStandardBom(object $test, string $modelId, array $colorways): void
{
    ewBomRule($test, $modelId, ['colorway_id' => $colorways['C01'], 'component_type' => 'ACETATE_SHEET', 'component_code' => 'MAZZ-M1001', 'thickness_mm' => 6, 'quantity_per_unit' => 0.02, 'yield_factor' => 0.62, 'unit' => 'SHEET', 'stock_on_hand' => 100]);
    ewBomRule($test, $modelId, ['component_type' => 'HINGE', 'component_code' => 'HINGE-FLEX', 'quantity_per_unit' => 2, 'stock_on_hand' => 100000]);
    ewBomRule($test, $modelId, ['component_type' => 'CASE', 'component_code' => 'CASE-BRANDED', 'quantity_per_unit' => 1, 'stock_on_hand' => 100000]);
}

function ewWorkshop(object $test, string $name): Contact
{
    return Contact::factory()->create(['tenant_id' => $test->tenant->id, 'company_name' => $name, 'country' => 'IT', 'type' => 'supplier']);
}

function ewCustomer(object $test, string $name = 'Ottica Rossi'): Contact
{
    return Contact::factory()->create(['tenant_id' => $test->tenant->id, 'company_name' => $name, 'country' => 'IT']);
}
