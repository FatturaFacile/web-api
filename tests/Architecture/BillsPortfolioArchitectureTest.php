<?php

declare(strict_types=1);

arch('the bills portfolio domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\BillsPortfolio\Domain')
    ->not->toUse(['Modules\BillsPortfolio\Http', 'Modules\BillsPortfolio\Models', 'Modules\BillsPortfolio\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the bills portfolio controllers keep no database facade')
    ->expect('Modules\BillsPortfolio\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the bills portfolio controllers go through the application layer, never the domain services')
    ->expect('Modules\BillsPortfolio\Http\Controllers')
    ->not->toUse(['Modules\BillsPortfolio\Domain\Services']);

arch('the bills portfolio enums are enums')
    ->expect('Modules\BillsPortfolio\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\BillsPortfolio\Domain\Enums\Concerns');

arch('the bills portfolio models are final enterprise models')
    ->expect('Modules\BillsPortfolio\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the bills portfolio requests and resources are final')
    ->expect(['Modules\BillsPortfolio\Http\Requests', 'Modules\BillsPortfolio\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\BillsPortfolio\Http\Requests\Concerns');

arch('the bills portfolio domain services are final')
    ->expect('Modules\BillsPortfolio\Domain\Services')
    ->toBeFinal();

test('the bills portfolio controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/106_BillsPortfolio/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the bills portfolio module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_BillsPortfolio', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every table of the bills portfolio module carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_02_13_000100_create_bills_portfolio_mod229_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")
        ->and(substr_count($migration, 'Schema::create('))->toBe(9)
        ->and(substr_count($migration, '$this->base($table)'))->toBe(9);
});

test('the lifecycle trail is immutable', function (): void {
    $model = (string) file_get_contents(dirname(__DIR__, 2).'/modules/106_BillsPortfolio/src/Models/EffectLifecycleEvent.php');

    expect($model)->toContain('lifecycle_event_immutable');
});
