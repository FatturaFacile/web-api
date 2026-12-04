<?php

declare(strict_types=1);

arch('the workshop domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\WorkshopTireShop\Domain')
    ->not->toUse(['Modules\WorkshopTireShop\Http', 'Modules\WorkshopTireShop\Models', 'Modules\WorkshopTireShop\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the workshop controllers keep no database facade')
    ->expect('Modules\WorkshopTireShop\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the workshop controllers go through the application layer, never the domain services')
    ->expect('Modules\WorkshopTireShop\Http\Controllers')
    ->not->toUse(['Modules\WorkshopTireShop\Domain\Services']);

arch('the workshop enums are enums')
    ->expect('Modules\WorkshopTireShop\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\WorkshopTireShop\Domain\Enums\Concerns');

arch('the workshop models are final enterprise models')
    ->expect('Modules\WorkshopTireShop\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the workshop requests and resources are final')
    ->expect(['Modules\WorkshopTireShop\Http\Requests', 'Modules\WorkshopTireShop\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\WorkshopTireShop\Http\Requests\Concerns');

arch('the workshop domain services are final')
    ->expect('Modules\WorkshopTireShop\Domain\Services')
    ->toBeFinal();

test('the workshop controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/117_WorkshopTireShop/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the workshop vertical declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/117_WorkshopTireShop', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every write endpoint of the workshop vertical uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/117_WorkshopTireShop/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every table of the workshop vertical carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_12_05_000100_create_workshop_tire_shop_mod124_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(15);
});
