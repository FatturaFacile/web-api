<?php

declare(strict_types=1);
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Http\Resources\Json\JsonResource;

arch('the financial planning domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\StrategicFinancialPlanning\Domain')
    ->not->toUse(['Modules\StrategicFinancialPlanning\Http', 'Modules\StrategicFinancialPlanning\Models', 'Modules\StrategicFinancialPlanning\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the financial planning controllers keep no database facade and no models')
    ->expect('Modules\StrategicFinancialPlanning\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\StrategicFinancialPlanning\Models\ProjectedStatementMonthly', 'Modules\StrategicFinancialPlanning\Models\ScenarioAssumption']);

arch('the financial planning enums are enums')
    ->expect('Modules\StrategicFinancialPlanning\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\StrategicFinancialPlanning\Domain\Enums\Concerns');

arch('the financial planning models are final enterprise models')
    ->expect('Modules\StrategicFinancialPlanning\Models')
    ->toBeFinal()
    ->toExtend(BaseEnterpriseModel::class);

arch('the financial planning domain services are final')
    ->expect('Modules\StrategicFinancialPlanning\Domain\Services')
    ->toBeFinal();

arch('the financial planning resources are JSON resources')
    ->expect('Modules\StrategicFinancialPlanning\Http\Resources')
    ->toExtend(JsonResource::class);

arch('the financial planning form requests are form requests')
    ->expect('Modules\StrategicFinancialPlanning\Http\Requests')
    ->toExtend(FormRequest::class)
    ->ignoring('Modules\StrategicFinancialPlanning\Http\Requests\Concerns');

test('the financial planning controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/106_StrategicFinancialPlanning/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('no debugging call is left in the financial planning module', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_StrategicFinancialPlanning', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\s*\(/');
        }
    }
});

test('every class of the financial planning module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_StrategicFinancialPlanning', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every table of the financial planning module carries a nullable tenant id and an audit trail', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_02_13_000100_create_strategic_financial_planning_mod228_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(9)
        ->and(substr_count($migration, '$this->base($table);'))->toBe(9)->and(substr_count($migration, '$this->audit($table);'))->toBe(9);
});

test('the migration and the seeded texts use no engine specific SQL', function (): void {
    $migration = strtolower((string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_02_13_000100_create_strategic_financial_planning_mod228_tables.php'));

    foreach (['ilike', '::jsonb', 'distinct on', 'db::statement', 'db::unprepared', 'pragma'] as $forbidden) {
        expect($migration)->not->toContain($forbidden);
    }
});

test('the financial planning texts are written once in the seeded dictionary, never in the language files of the module', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $file = (array) require dirname(__DIR__, 2)."/lang/{$locale}/strategic_financial_planning.php";

        expect(array_keys($file))->toBe(['messages', 'errors']);
    }
});
