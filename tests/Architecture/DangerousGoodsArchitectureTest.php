<?php

declare(strict_types=1);

arch('the dangerous goods domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\DangerousGoods\Domain')
    ->not->toUse(['Modules\DangerousGoods\Http', 'Modules\DangerousGoods\Models', 'Modules\DangerousGoods\Application', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the dangerous goods domain does not depend on other modules')
    ->expect('Modules\DangerousGoods\Domain')
    ->not->toUse(['Modules\Invoicing', 'Modules\Inventory', 'Modules\Logistics']);

arch('the dangerous goods controllers keep no database facade')
    ->expect('Modules\DangerousGoods\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the dangerous goods controllers go through the application layer, never the domain services')
    ->expect('Modules\DangerousGoods\Http\Controllers')
    ->not->toUse(['Modules\DangerousGoods\Domain\Services']);

arch('the dangerous goods enums are enums')
    ->expect('Modules\DangerousGoods\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\DangerousGoods\Domain\Enums\Concerns');

arch('the dangerous goods models are final enterprise models')
    ->expect('Modules\DangerousGoods\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the dangerous goods requests and resources are final')
    ->expect(['Modules\DangerousGoods\Http\Requests', 'Modules\DangerousGoods\Http\Resources'])
    ->toBeFinal();

arch('the dangerous goods domain services and value objects are final')
    ->expect(['Modules\DangerousGoods\Domain\Services', 'Modules\DangerousGoods\Domain\ValueObjects'])
    ->toBeFinal();

arch('the platform never depends on the dangerous goods module: it only knows the annex contract')
    ->expect('App')
    ->not->toUse('Modules\DangerousGoods');

test('the dangerous goods controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/98_DangerousGoods/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every write endpoint of the dangerous goods module uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/98_DangerousGoods/src/Http/Controllers/*.php') ?: [] as $file) {
        // A POST, PUT or DELETE action that takes a body takes a FormRequest, never the bare Request.
        expect((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every class of the dangerous goods module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/98_DangerousGoods', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the ledger model forbids rewriting the evidentiary fields and deleting rows', function (): void {
    $source = (string) file_get_contents(dirname(__DIR__, 2).'/modules/98_DangerousGoods/src/Models/CustomerSdsDelivery.php');

    expect($source)->toContain('MUTABLE')->and($source)->toContain('::updating(')->and($source)->toContain('::deleting(');
});

test('every table of the dangerous goods module carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_dangerous_goods_mod236_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(8);
});

test('the module is registered: provider, autoload, feature flag and access rules', function (): void {
    $root = dirname(__DIR__, 2);

    expect((string) file_get_contents($root.'/bootstrap/providers.php'))->toContain('DangerousGoodsServiceProvider::class')
        ->and((string) file_get_contents($root.'/composer.json'))->toContain('"Modules\\\\DangerousGoods\\\\": "modules/98_DangerousGoods/src/"')
        ->and((string) file_get_contents($root.'/config/features.php'))->toContain("'dangerous_goods'")
        ->and((string) file_get_contents($root.'/config/permissions.php'))->toContain("'dangerous_goods' => [");
});

test('no hard coded user facing text: the module reads its texts from the translation store', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/98_DangerousGoods/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (! str_ends_with($file->getFilename(), '.php')) {
            continue;
        }

        // The module has no lang file and no __() / trans() call: AdrDictionary is the only source of texts.
        expect((string) file_get_contents($file->getPathname()))->not->toMatch('/[^\w>]__\(|[^\w>]trans\(/');
    }

    expect(file_exists(dirname(__DIR__, 2).'/lang/en/dangerous_goods.php'))->toBeFalse();
});
