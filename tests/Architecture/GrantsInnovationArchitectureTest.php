<?php

declare(strict_types=1);

arch('the grants domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\GrantsInnovation\Domain')
    ->not->toUse(['Modules\GrantsInnovation\Http', 'Modules\GrantsInnovation\Models', 'Modules\GrantsInnovation\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the grants controllers keep no database facade')
    ->expect('Modules\GrantsInnovation\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the grants controllers go through the application layer, never the domain services')
    ->expect('Modules\GrantsInnovation\Http\Controllers')
    ->not->toUse(['Modules\GrantsInnovation\Domain\Services']);

arch('the grants enums are enums')
    ->expect('Modules\GrantsInnovation\Domain\Enums')
    ->toBeEnums();

arch('the grants models are final enterprise models')
    ->expect('Modules\GrantsInnovation\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the grants requests and resources are final')
    ->expect(['Modules\GrantsInnovation\Http\Requests', 'Modules\GrantsInnovation\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\GrantsInnovation\Http\Requests\Concerns');

arch('the grants domain services, application services and commands are final')
    ->expect(['Modules\GrantsInnovation\Domain\Services', 'Modules\GrantsInnovation\Application\Services', 'Modules\GrantsInnovation\Application\Commands'])
    ->toBeFinal();

test('the grants controllers never validate inline and never take the bare request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/108_GrantsInnovation/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        expect($source)->not->toContain('->validate(')->and($source)->not->toContain('(Request $request');
    }
});

test('every class of the grants module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/108_GrantsInnovation', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every write endpoint of the grants module that takes a body uses a form request', function (): void {
    $routes = (string) file_get_contents(dirname(__DIR__, 2).'/modules/108_GrantsInnovation/routes/api.php');

    expect($routes)->toContain("middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:grants'])");

    foreach (glob(dirname(__DIR__, 2).'/modules/108_GrantsInnovation/src/Http/Controllers/*.php') ?: [] as $file) {
        preg_match_all('/public function (store|update|simulate|sign|scan|regularize|completeRegularization|exAnte|exPost|interconnection|auditor|utilize|sync|linkPurchaseOrder|storeMilestone|updateMilestone|storePartnerPayment)\(([^)]*)\)/', (string) file_get_contents($file), $matches, PREG_SET_ORDER);

        foreach ($matches as $match) {
            expect($match[2])->toContain('Request $request');
        }
    }
});

test('every table of the grants module carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_grants_innovation_mod385_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(10);
});

test('the money columns of the grants tables are decimals, never floats', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_grants_innovation_mod385_tables.php');

    expect($migration)->not->toContain('->float(')->and($migration)->not->toContain('->double(')->and($migration)->not->toContain('jsonb');
});
