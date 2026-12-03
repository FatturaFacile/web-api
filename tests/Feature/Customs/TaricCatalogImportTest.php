<?php

declare(strict_types=1);

use App\Models\CustomsTaricCode;
use App\Models\Tenant;
use App\Models\User;
use Database\Seeders\CustomsAndPemOriginSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

uses(RefreshDatabase::class);

function taricTempFile(string $extension, string $content): string
{
    $path = sys_get_temp_dir().DIRECTORY_SEPARATOR.'taric-'.Str::random(8).'.'.$extension;
    file_put_contents($path, $content);

    return $path;
}

test('the seeder fills the structured duty of the TARIC examples and stays idempotent', function (): void {
    $this->seed(CustomsAndPemOriginSeeder::class);
    $this->seed(CustomsAndPemOriginSeeder::class);

    $screws = CustomsTaricCode::where('code', '7318159590')->firstOrFail();
    expect($screws->duty_rate_percent)->toBe('3.7000')->and($screws->source)->toBe('seed')->and($screws->measures_json[0]['type'])->toBe('anti_dumping_watch')
        ->and(CustomsTaricCode::where('code', '8471300000')->value('duty_rate_percent'))->toBe('0.0000')
        ->and(CustomsTaricCode::where('code', '7318159590')->count())->toBe(1);
});

test('a CSV import creates then updates codes with validity, duties and measures', function (): void {
    $memory = fopen('php://memory', 'w+');
    foreach ([
        ['code', 'description_it', 'description_en', 'supplementary_unit', 'duty_rate_percent', 'duty_specific_amount', 'duty_specific_currency', 'duty_specific_unit', 'valid_from', 'valid_to', 'measures'],
        ['8517130000', 'Smartphone', 'Smartphones', 'p/st', '0', '', '', '', '2024-01-01', '', ''],
        ['220421', 'Vino', 'Wine', 'l', '', '13,10', 'EUR', 'hl', '2024-01-01', '2026-12-31', '[{"type":"preferential","geographical_area":"CH","rate_percent":0}]'],
    ] as $row) {
        fputcsv($memory, $row, ';', '"', '');
    }
    rewind($memory);
    $csv = (string) stream_get_contents($memory);
    fclose($memory);
    $path = taricTempFile('csv', $csv);

    expect(Artisan::call('fatturafacile:customs:import-taric', ['file' => $path]))->toBe(0);
    $phone = CustomsTaricCode::where('code', '8517130000')->firstOrFail();
    $wine = CustomsTaricCode::where('code', '220421')->firstOrFail();

    expect($phone->level->value)->toBe('TARIC10')->and($phone->chapter)->toBe('85')->and($phone->description)->toBe(['it' => 'Smartphone', 'en' => 'Smartphones'])
        ->and($phone->valid_from->toDateString())->toBe('2024-01-01')->and($phone->valid_to)->toBeNull()->and($phone->duty_rate_percent)->toBe('0.0000')
        ->and($phone->source)->toBe('import')->and($phone->imported_at)->not->toBeNull()
        ->and($wine->level->value)->toBe('HS6')->and($wine->duty_specific_amount)->toBe('13.1000')->and($wine->duty_specific_currency)->toBe('EUR')
        ->and($wine->measures_json[0])->toMatchArray(['type' => 'preferential', 'geographical_area' => 'CH']);

    $again = str_replace('Smartphones', 'Mobile phones', $csv);
    expect(Artisan::call('fatturafacile:customs:import-taric', ['file' => taricTempFile('csv', $again)]))->toBe(0);
    expect(CustomsTaricCode::count())->toBe(2)->and(CustomsTaricCode::where('code', '8517130000')->firstOrFail()->description['en'])->toBe('Mobile phones');
    @unlink($path);
});

test('an XML import reads codes, validity, duty and measures and a dry run writes nothing', function (): void {
    $xml = '<?xml version="1.0" encoding="UTF-8"?><codes>'
        .'<code id="87032190"><description lang="en">Passenger cars up to 1000 cc</description><description lang="de">Personenwagen bis 1000 ccm</description>'
        .'<supplementary_unit>p/st</supplementary_unit><duty rate_percent="10"/><validity from="2025-01-01" to="2027-12-31"/>'
        .'<measure type="third_country_duty" geographical_area="ERGA OMNES" rate_percent="10" legal_base="Reg. 2658/87"/></code>'
        .'<code goods_nomenclature_item_id="0101210000" validity_start_date="2024-06-01"><description lang="it">Cavalli riproduttori di razza pura</description></code>'
        .'</codes>';
    $path = taricTempFile('xml', $xml);

    expect(Artisan::call('fatturafacile:customs:import-taric', ['file' => $path, '--dry-run' => true]))->toBe(0)
        ->and(Artisan::output())->toContain('created 2');
    expect(CustomsTaricCode::count())->toBe(0);

    expect(Artisan::call('fatturafacile:customs:import-taric', ['file' => $path]))->toBe(0);
    $car = CustomsTaricCode::where('code', '87032190')->firstOrFail();
    expect($car->duty_rate_percent)->toBe('10.0000')->and($car->valid_to->toDateString())->toBe('2027-12-31')->and($car->description['de'])->toBe('Personenwagen bis 1000 ccm')
        ->and($car->measures_json[0])->toMatchArray(['type' => 'third_country_duty', 'legal_base' => 'Reg. 2658/87'])
        ->and(CustomsTaricCode::where('code', '0101210000')->firstOrFail()->valid_from->toDateString())->toBe('2024-06-01');
    @unlink($path);
});

test('invalid rows are skipped and reported and the command fails without losing the valid ones', function (): void {
    $csv = "code,description_en,duty_rate_percent,valid_from,valid_to\n"
        ."123,Too short,1,,\n"
        ."84713000,No dates ok,2,,\n"
        ."84713010,Bad range,2,2026-05-01,2026-04-01\n"
        ."84713020,Bad duty,abc,,\n"
        ."84713030,,1,,\n";
    $path = taricTempFile('csv', $csv);

    expect(Artisan::call('fatturafacile:customs:import-taric', ['file' => $path]))->toBe(1)
        ->and(Artisan::output())->toContain('skipped 4')->toContain('invalid validity range')->toContain('invalid duty value')->toContain('no description');
    expect(CustomsTaricCode::pluck('code')->all())->toBe(['84713000']);
    expect(Artisan::call('fatturafacile:customs:import-taric', ['file' => '/nonexistent/file.csv']))->toBe(1);
    expect(Artisan::call('fatturafacile:customs:import-taric', ['file' => $path, '--format' => 'json']))->toBe(1);
    @unlink($path);
});

test('the catalog API exposes the structured columns, filters by validity date and validates them', function (): void {
    $tenant = Tenant::factory()->create();
    $user = User::factory()->create();
    $tenant->users()->attach($user->id, ['id' => (string) Str::uuid7(), 'role' => 'owner']);
    Sanctum::actingAs($user);
    $this->withHeader('X-Tenant-Id', $tenant->id);

    $payload = ['code' => '84713000', 'description' => ['en' => 'Laptops'], 'valid_from' => '2025-01-01', 'valid_to' => '2025-12-31', 'duty_rate_percent' => 1.5,
        'measures' => [['type' => 'third_country_duty', 'rate_percent' => 1.5]]];
    $created = $this->postJson('/api/v1/catalog/customs-taric-codes', $payload)->assertCreated()->json('data');
    expect($created['valid_from'])->toBe('2025-01-01')->and($created['duty_rate_percent'])->toBe('1.5000')->and($created['measures'][0]['type'])->toBe('third_country_duty');

    $this->postJson('/api/v1/catalog/customs-taric-codes', ['code' => '84713010', 'description' => ['en' => 'x'], 'valid_from' => '2025-02-01', 'valid_to' => '2025-01-01'])->assertUnprocessable();
    $this->postJson('/api/v1/catalog/customs-taric-codes', ['code' => '84713020', 'description' => ['en' => 'x'], 'duty_specific_amount' => 5])->assertUnprocessable();

    expect($this->getJson('/api/v1/catalog/customs-taric-codes?valid_on=2025-06-30')->assertOk()->json('data'))->toHaveCount(1);
    expect($this->getJson('/api/v1/catalog/customs-taric-codes?valid_on=2026-01-01')->assertOk()->json('data'))->toHaveCount(0);
});
