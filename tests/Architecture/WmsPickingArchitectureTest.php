<?php

declare(strict_types=1);

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Route;
use Tests\TestCase;

// The route table needs a booted application, which the architecture suite does not bind by default.
uses(TestCase::class);

arch('the wave picking controllers keep no database facade')
    ->expect('Modules\Wms\Http\Controllers\Picking')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the wave picking models are final enterprise models')
    ->expect([
        'Modules\Wms\Models\PickingWave', 'Modules\Wms\Models\PickingWaveRule', 'Modules\Wms\Models\PickingWaveOrder', 'Modules\Wms\Models\PickingCart',
        'Modules\Wms\Models\PickingCartSlot', 'Modules\Wms\Models\PickingTask', 'Modules\Wms\Models\PickingTaskLine', 'Modules\Wms\Models\PickingTaskLineAllocation',
        'Modules\Wms\Models\PackingStation', 'Modules\Wms\Models\PackingSession', 'Modules\Wms\Models\ShipmentParcel', 'Modules\Wms\Models\ShipmentParcelItem',
    ])
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the wave picking requests and resources are final')
    ->expect(['Modules\Wms\Http\Requests\Picking', 'Modules\Wms\Http\Resources\Picking'])
    ->toBeFinal();

arch('the wave picking services never use the HTTP layer')
    ->expect('Modules\Wms\Picking')
    ->not->toUse(['Illuminate\Http\Request', 'Modules\Wms\Http']);

arch('the wave picking routing helpers are pure: no database, no models')
    ->expect('Modules\Wms\Picking\Routing')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Illuminate\Database']);

test('every write route of wave picking is bound to a controller that validates through a form request', function (): void {
    $routes = collect(Route::getRoutes()->getRoutes())->filter(static fn ($route): bool => str_starts_with($route->uri(), 'api/v1/wms/picking') || str_starts_with($route->uri(), 'api/v1/wms/packing'));

    expect($routes->count())->toBeGreaterThan(40);

    foreach ($routes as $route) {
        if (! array_intersect($route->methods(), ['POST', 'PUT', 'PATCH'])) {
            continue;
        }

        $action = $route->getActionName();

        if (! str_contains($action, '@')) {
            continue;
        }

        [$controller, $method] = explode('@', $action);
        $parameters = (new ReflectionMethod($controller, $method))->getParameters();
        $requests = array_filter($parameters, static fn (ReflectionParameter $parameter): bool => $parameter->getType() instanceof ReflectionNamedType
            && is_subclass_of($parameter->getType()->getName(), FormRequest::class));

        // Actions without a body (release, cancel, close) type a form request too, so that authorisation lives in one place.
        expect($requests)->not->toBeEmpty("{$route->uri()} [{$action}] has no FormRequest");
    }
});
