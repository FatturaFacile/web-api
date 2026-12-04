<?php

declare(strict_types=1);

arch('the goods receiving controllers keep no database facade')
    ->expect('Modules\GoodsReceiving\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the goods receiving enums are enums')
    ->expect('Modules\GoodsReceiving\Enums')
    ->toBeEnums();

arch('the goods receiving models are final enterprise models')
    ->expect('Modules\GoodsReceiving\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the goods receiving requests and resources are final')
    ->expect(['Modules\GoodsReceiving\Http\Requests', 'Modules\GoodsReceiving\Http\Resources'])
    ->toBeFinal();

arch('the goods receiving services are final and never reach the HTTP layer')
    ->expect('Modules\GoodsReceiving\Services')
    ->toBeFinal()
    ->not->toUse(['Modules\GoodsReceiving\Http']);

arch('the foundation packages never depend on the goods receiving module')
    ->expect('Enterprise')
    ->not->toUse('Modules\GoodsReceiving');

test('the goods receiving controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/268_GoodsReceiving/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every write endpoint of the goods receiving module uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/268_GoodsReceiving/src/Http/Controllers/*.php') ?: [] as $file) {
        // A POST, PUT or DELETE action that takes a body takes a FormRequest, never the bare Request.
        expect((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every class of the goods receiving module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/268_GoodsReceiving', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the goods receiving module leaves no debug call behind', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/268_GoodsReceiving', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\(/');
        }
    }
});

test('the goods receiving tables do not reuse the legacy goods_receipts tables', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_11_20_000100_create_goods_receiving_mod047_tables.php');

    expect($migration)->not->toContain("Schema::create('goods_receipts'")->and($migration)->toContain("Schema::create('goods_receiving_receipts'");
});
