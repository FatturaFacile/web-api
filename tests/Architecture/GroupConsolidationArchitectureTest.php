<?php

declare(strict_types=1);

arch('the group consolidation domain is pure: no HTTP layer, no models, no application layer and no database facade')
    ->expect('Modules\GroupConsolidation\Domain')
    ->not->toUse(['Modules\GroupConsolidation\Http', 'Modules\GroupConsolidation\Models', 'Modules\GroupConsolidation\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB'])
    ->ignoring('Modules\GroupConsolidation\Domain\Exceptions');

arch('the group consolidation controllers keep no database facade')
    ->expect('Modules\GroupConsolidation\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the group consolidation controllers go through the application layer, never the domain services')
    ->expect('Modules\GroupConsolidation\Http\Controllers')
    ->not->toUse(['Modules\GroupConsolidation\Domain\Services']);

arch('the group consolidation enums are enums')
    ->expect('Modules\GroupConsolidation\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\GroupConsolidation\Domain\Enums\Concerns');

arch('the group consolidation models are final enterprise models')
    ->expect('Modules\GroupConsolidation\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the group consolidation requests, resources, handlers and commands are final')
    ->expect(['Modules\GroupConsolidation\Http\Requests', 'Modules\GroupConsolidation\Http\Resources', 'Modules\GroupConsolidation\Application\Handlers', 'Modules\GroupConsolidation\Application\Commands'])
    ->toBeFinal();

arch('the group consolidation commands and queries are readonly value objects')
    ->expect(['Modules\GroupConsolidation\Application\Commands', 'Modules\GroupConsolidation\Domain\Data'])
    ->toBeReadonly();

arch('the foundation packages never depend on the group consolidation module')
    ->expect('Enterprise')
    ->not->toUse('Modules\GroupConsolidation');

test('the group consolidation controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/108_GroupConsolidation/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the group consolidation module declares strict types and leaves no debug call', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/108_GroupConsolidation', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (! str_ends_with($file->getFilename(), '.php')) {
            continue;
        }

        $source = (string) file_get_contents($file->getPathname());
        expect($source)->toContain('declare(strict_types=1);')
            ->and($source)->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\s*\(/');
    }
});

test('every group consolidation route is protected by authentication, the tenant and the module access', function (): void {
    $routes = collect(app('router')->getRoutes()->getRoutes())->filter(static fn ($route): bool => str_starts_with($route->uri(), 'api/v1/group-consolidation'));

    expect($routes)->not->toBeEmpty();

    foreach ($routes as $route) {
        expect($route->gatherMiddleware())->toContain('auth:sanctum')->and($route->gatherMiddleware())->toContain('tenant')->and($route->gatherMiddleware())->toContain('module.access:group_consolidation');
    }
});
