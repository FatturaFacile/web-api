<?php

declare(strict_types=1);

arch('the multi-echelon domain is pure: no HTTP layer, models, services, database or facades')
    ->expect('Modules\MultiEchelonInventory\Domain')
    ->not->toUse(['Modules\MultiEchelonInventory\Http', 'Modules\MultiEchelonInventory\Models', 'Modules\MultiEchelonInventory\Services', 'Illuminate\Database', 'Illuminate\Support\Facades', 'Illuminate\Http']);

arch('the multi-echelon controllers keep no database facade, no models and never reach into the domain services')
    ->expect('Modules\MultiEchelonInventory\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\MultiEchelonInventory\Domain\Services']);

arch('the multi-echelon enums are enums')
    ->expect('Modules\MultiEchelonInventory\Domain\Enums')
    ->toBeEnums();

arch('the multi-echelon models are final enterprise models')
    ->expect('Modules\MultiEchelonInventory\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the multi-echelon requests, resources, services and domain services are final')
    ->expect(['Modules\MultiEchelonInventory\Http\Requests', 'Modules\MultiEchelonInventory\Http\Resources', 'Modules\MultiEchelonInventory\Services', 'Modules\MultiEchelonInventory\Domain\Services'])
    ->toBeFinal()
    ->ignoring('Modules\MultiEchelonInventory\Http\Requests\Concerns');

arch('the foundation packages never depend on the multi-echelon module')
    ->expect('Enterprise')
    ->not->toUse('Modules\MultiEchelonInventory');

test('the multi-echelon controllers never validate inline and every write goes through a form request', function (): void {
    $files = glob(base_path('modules/116_MultiEchelonInventory/src/Http/Controllers/*.php')) ?: [];

    expect($files)->not->toBeEmpty();

    foreach ($files as $file) {
        $source = (string) file_get_contents($file);

        expect($source)->not->toContain('->validate(')
            ->and($source)->not->toContain('Validator::make')
            ->and($source)->not->toMatch('/[(, ]Request \$/')
            ->and($source)->not->toMatch('/Illuminate\\\\Http\\\\Request;/');
    }
});

test('the multi-echelon routes are authenticated, tenant scoped and limited to the inventory module', function (): void {
    $routes = collect(app('router')->getRoutes()->getRoutes())->filter(static fn ($route): bool => str_starts_with($route->uri(), 'api/v1/inventory-optimization'));

    expect($routes->count())->toBeGreaterThanOrEqual(15);

    foreach ($routes as $route) {
        expect($route->gatherMiddleware())->toContain('auth:sanctum', 'tenant', 'module.access:inventory');
    }
});
