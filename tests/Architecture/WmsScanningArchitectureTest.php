<?php

declare(strict_types=1);

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Route;

arch('the scanning controllers keep no database facade')
    ->expect('Modules\Wms\Http\Controllers\Scanning')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the scanning models are final enterprise models')
    ->expect([
        'Modules\Wms\Scanning\Models\WmsScannerDevice', 'Modules\Wms\Scanning\Models\WmsScannerProfile',
        'Modules\Wms\Scanning\Models\WmsScanEvent', 'Modules\Wms\Scanning\Models\WmsScanSyncLog',
    ])
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the scanning requests and resources are final')
    ->expect(['Modules\Wms\Http\Requests\Scanning', 'Modules\Wms\Http\Resources\Scanning'])
    ->toBeFinal()
    ->ignoring('Modules\Wms\Http\Requests\Scanning\ScanWorkflowRequest');

arch('the scanning services and flows never use the HTTP layer')
    ->expect('Modules\Wms\Scanning')
    ->not->toUse(['Illuminate\Http\Request', 'Modules\Wms\Http']);

arch('the GS1 and EPC decoders are pure: no database, no models')
    ->expect('Modules\Wms\Scanning\Gs1')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Illuminate\Database']);

arch('the scanning enumerations are backed enums')
    ->expect('Modules\Wms\Scanning\Enums')
    ->toBeEnums();

test('every write route of the scanning API is bound to a controller that validates through a form request', function (): void {
    $routes = collect(Route::getRoutes()->getRoutes())->filter(static fn ($route): bool => str_contains($route->getActionName(), 'Modules\\Wms\\Http\\Controllers\\Scanning\\'));

    expect($routes->count())->toBeGreaterThan(25);

    foreach ($routes as $route) {
        if (! array_intersect($route->methods(), ['POST', 'PUT', 'PATCH'])) {
            continue;
        }

        [$controller, $method] = explode('@', $route->getActionName());
        $requests = array_filter(
            (new ReflectionMethod($controller, $method))->getParameters(),
            static fn (ReflectionParameter $parameter): bool => $parameter->getType() instanceof ReflectionNamedType
                && is_subclass_of($parameter->getType()->getName(), FormRequest::class),
        );

        expect($requests)->not->toBeEmpty("{$route->uri()} [{$route->getActionName()}] has no FormRequest");
    }
});

test('every route of the scanning API is behind authentication and the tenant middleware', function (): void {
    $routes = collect(Route::getRoutes()->getRoutes())->filter(static fn ($route): bool => str_contains($route->getActionName(), 'Modules\\Wms\\Http\\Controllers\\Scanning\\'));

    foreach ($routes as $route) {
        expect($route->gatherMiddleware())->toContain('auth:sanctum', 'tenant', 'module.access:wms');
    }
});
