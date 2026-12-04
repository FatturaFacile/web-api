<?php

declare(strict_types=1);

arch('the POS domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\PosTerminal\Domain')
    ->not->toUse(['Modules\PosTerminal\Http', 'Modules\PosTerminal\Models', 'Modules\PosTerminal\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the POS controllers keep no database facade and never reach the domain services')
    ->expect('Modules\PosTerminal\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\PosTerminal\Domain\Services']);

arch('the POS enums are enums')
    ->expect('Modules\PosTerminal\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\PosTerminal\Domain\Enums\Concerns');

arch('the POS models are final enterprise models')
    ->expect('Modules\PosTerminal\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the POS requests, resources and handlers are final')
    ->expect(['Modules\PosTerminal\Http\Requests', 'Modules\PosTerminal\Http\Resources', 'Modules\PosTerminal\Application\Handlers', 'Modules\PosTerminal\Application\Commands', 'Modules\PosTerminal\Application\Queries'])
    ->toBeFinal()
    ->ignoring('Modules\PosTerminal\Http\Requests\Concerns');

test('the POS controllers never validate inline and never take a bare request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/120_PosTerminal/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        expect($source)->not->toContain('->validate(')->and($source)->not->toContain('(Request $request');
    }
});

test('every class of the POS module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/120_PosTerminal', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every new table of the POS migration carries a nullable tenant id and the order uuid is unique per tenant', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_pos_terminal_mod085_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")
        ->and(substr_count($migration, 'Schema::create('))->toBe(5)
        ->and($migration)->toContain("unique(['tenant_id', 'client_offline_uuid']");
});
