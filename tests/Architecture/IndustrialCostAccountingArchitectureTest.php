<?php

declare(strict_types=1);

arch('the industrial cost domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\IndustrialCostAccounting\Domain')
    ->not->toUse(['Modules\IndustrialCostAccounting\Http', 'Modules\IndustrialCostAccounting\Models', 'Modules\IndustrialCostAccounting\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB'])
    ->ignoring('Modules\IndustrialCostAccounting\Domain\Exceptions');

arch('the industrial cost controllers keep no database facade')
    ->expect('Modules\IndustrialCostAccounting\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the industrial cost controllers go through the application layer, never the domain services')
    ->expect('Modules\IndustrialCostAccounting\Http\Controllers')
    ->not->toUse(['Modules\IndustrialCostAccounting\Domain\Services']);

arch('the industrial cost enums are enums')
    ->expect('Modules\IndustrialCostAccounting\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\IndustrialCostAccounting\Domain\Enums\Concerns');

arch('the industrial cost models are final enterprise models')
    ->expect('Modules\IndustrialCostAccounting\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the industrial cost requests and resources are final')
    ->expect(['Modules\IndustrialCostAccounting\Http\Requests', 'Modules\IndustrialCostAccounting\Http\Resources'])
    ->toBeFinal();

arch('the cost accounting strategies implement the methodology interface')
    ->expect('Modules\IndustrialCostAccounting\Domain\Strategies')
    ->toImplement('Modules\IndustrialCostAccounting\Domain\Contracts\CostAccountingMethodologyStrategyInterface')
    ->toBeFinal();

test('the industrial cost controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/106_IndustrialCostAccounting/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(')->and((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every class of the industrial cost module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_IndustrialCostAccounting', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every table of the industrial cost module carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_industrial_cost_accounting_mod148_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(8);
});
