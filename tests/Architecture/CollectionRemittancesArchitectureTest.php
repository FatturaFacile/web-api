<?php

declare(strict_types=1);

arch('the collection remittances domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\CollectionRemittances\Domain')
    ->not->toUse(['Modules\CollectionRemittances\Http', 'Modules\CollectionRemittances\Models', 'Modules\CollectionRemittances\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the collection remittances controllers keep no database facade')
    ->expect('Modules\CollectionRemittances\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the collection remittances controllers go through the application layer, never the domain services')
    ->expect('Modules\CollectionRemittances\Http\Controllers')
    ->not->toUse(['Modules\CollectionRemittances\Domain\Services']);

arch('the collection remittances enums are enums')
    ->expect('Modules\CollectionRemittances\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\CollectionRemittances\Domain\Enums\Concerns');

arch('the collection remittances models are final enterprise models')
    ->expect('Modules\CollectionRemittances\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the collection remittances requests and resources are final')
    ->expect(['Modules\CollectionRemittances\Http\Requests', 'Modules\CollectionRemittances\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\CollectionRemittances\Http\Requests\Concerns');

arch('the collection remittances domain services are final')
    ->expect('Modules\CollectionRemittances\Domain\Services')
    ->toBeFinal();

test('the collection remittances controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/105_CollectionRemittances/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the collection remittances module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/105_CollectionRemittances', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every table of the collection remittances module carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_collection_remittances_mod146_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(9);
});
