<?php

declare(strict_types=1);

arch('the tax engine domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\InternationalTaxEngine\Domain')
    ->not->toUse(['Modules\InternationalTaxEngine\Http', 'Modules\InternationalTaxEngine\Models', 'Modules\InternationalTaxEngine\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the tax engine controllers keep no database facade and never use the domain services')
    ->expect('Modules\InternationalTaxEngine\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\InternationalTaxEngine\Domain\Services']);

arch('the tax engine enums are enums')
    ->expect('Modules\InternationalTaxEngine\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\InternationalTaxEngine\Domain\Enums\Concerns');

arch('the tax engine strategies implement the cross-border contract')
    ->expect('Modules\InternationalTaxEngine\Domain\Strategies')
    ->toImplement('Modules\InternationalTaxEngine\Domain\Contracts\ICrossBorderTaxEngineStrategy')
    ->ignoring('Modules\InternationalTaxEngine\Domain\Strategies\AbstractCrossBorderStrategy');

arch('the tax engine models are final enterprise models')
    ->expect('Modules\InternationalTaxEngine\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the tax engine requests, resources and domain services are final')
    ->expect(['Modules\InternationalTaxEngine\Http\Requests', 'Modules\InternationalTaxEngine\Http\Resources', 'Modules\InternationalTaxEngine\Domain\Services'])
    ->toBeFinal()
    ->ignoring('Modules\InternationalTaxEngine\Http\Requests\Concerns');

test('the tax engine controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/100_InternationalTaxEngine/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(')->and((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every class of the tax engine declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/100_InternationalTaxEngine', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every table of the tax engine carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_02_05_000100_create_international_tax_engine_mod184_tables.php');

    // One shared helper adds the nullable tenant id to every table; a table that skipped it would not call the helper.
    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(11);
});
