<?php

declare(strict_types=1);

arch('the debt and leasing domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\DebtAndLeasing\Domain')
    ->not->toUse(['Modules\DebtAndLeasing\Http', 'Modules\DebtAndLeasing\Models', 'Modules\DebtAndLeasing\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the debt and leasing controllers keep no database facade')
    ->expect('Modules\DebtAndLeasing\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the debt and leasing controllers go through the application layer, never the domain services')
    ->expect('Modules\DebtAndLeasing\Http\Controllers')
    ->not->toUse(['Modules\DebtAndLeasing\Domain\Services']);

arch('the debt and leasing enums are enums')
    ->expect('Modules\DebtAndLeasing\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\DebtAndLeasing\Domain\Enums\Concerns');

arch('the debt and leasing models are final enterprise models')
    ->expect('Modules\DebtAndLeasing\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the debt and leasing requests and resources are final')
    ->expect(['Modules\DebtAndLeasing\Http\Requests', 'Modules\DebtAndLeasing\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\DebtAndLeasing\Http\Requests\Concerns');

arch('the debt and leasing domain services are final')
    ->expect('Modules\DebtAndLeasing\Domain\Services')
    ->toBeFinal();

test('the debt and leasing controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/106_DebtAndLeasing/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the debt and leasing module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_DebtAndLeasing', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every table of the debt and leasing module carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_02_13_000100_create_debt_and_leasing_mod147_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(9);
});
