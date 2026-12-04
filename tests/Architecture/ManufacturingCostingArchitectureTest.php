<?php

declare(strict_types=1);

arch('the manufacturing costing domain is pure: no HTTP layer, no models, no application layer and no database facade')
    ->expect('Modules\ManufacturingCosting\Domain')
    ->not->toUse(['Modules\ManufacturingCosting\Http', 'Modules\ManufacturingCosting\Models', 'Modules\ManufacturingCosting\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB'])
    ->ignoring('Modules\ManufacturingCosting\Domain\Exceptions');

arch('the manufacturing costing controllers keep no database facade')
    ->expect('Modules\ManufacturingCosting\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the manufacturing costing controllers go through the application layer, never the domain services')
    ->expect('Modules\ManufacturingCosting\Http\Controllers')
    ->not->toUse(['Modules\ManufacturingCosting\Domain\Services']);

arch('the manufacturing costing enums are enums')
    ->expect('Modules\ManufacturingCosting\Domain\Enums')
    ->toBeEnums();

arch('the manufacturing costing models are final enterprise models')
    ->expect('Modules\ManufacturingCosting\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the manufacturing costing requests, resources, handlers and commands are final')
    ->expect(['Modules\ManufacturingCosting\Http\Requests', 'Modules\ManufacturingCosting\Http\Resources', 'Modules\ManufacturingCosting\Application\Handlers', 'Modules\ManufacturingCosting\Application\Commands'])
    ->toBeFinal();

arch('the manufacturing costing commands are readonly value objects')
    ->expect('Modules\ManufacturingCosting\Application\Commands')
    ->toBeReadonly();

arch('the foundation packages never depend on the manufacturing costing module')
    ->expect('Enterprise')
    ->not->toUse('Modules\ManufacturingCosting');

test('the manufacturing costing controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/107_ManufacturingCosting/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(')->and((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every class of the manufacturing costing module declares strict types and leaves no debug call', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/107_ManufacturingCosting', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (! str_ends_with($file->getFilename(), '.php')) {
            continue;
        }
        $source = (string) file_get_contents($file->getPathname());
        expect($source)->toContain('declare(strict_types=1);')
            ->and($source)->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\s*\(/');
    }
});

test('every manufacturing costing route is protected by authentication, the tenant and the module access', function (): void {
    $routes = collect(app('router')->getRoutes()->getRoutes())->filter(static fn ($route): bool => str_starts_with($route->uri(), 'api/v1/manufacturing/costing'));

    expect($routes)->not->toBeEmpty();
    foreach ($routes as $route) {
        expect($route->gatherMiddleware())->toContain('auth:sanctum')->and($route->gatherMiddleware())->toContain('tenant')->and($route->gatherMiddleware())->toContain('module.access:manufacturing_costing');
    }
});

test('the backend dictionaries of the manufacturing costing module have the same keys in the four languages', function (): void {
    $reference = require dirname(__DIR__, 2).'/lang/en/manufacturing_costing.php';
    $flatten = static function (array $group, string $prefix = '') use (&$flatten): array {
        $keys = [];
        foreach ($group as $key => $value) {
            is_array($value) ? $keys = [...$keys, ...$flatten($value, $prefix.$key.'.')] : $keys[] = $prefix.$key;
        }

        return $keys;
    };
    $expected = $flatten($reference);

    foreach (['it', 'de', 'fr'] as $locale) {
        $dictionary = require dirname(__DIR__, 2)."/lang/{$locale}/manufacturing_costing.php";
        expect($flatten($dictionary))->toEqualCanonicalizing($expected);
    }
});
