<?php

declare(strict_types=1);

arch('the dock scheduling domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\DockScheduling\Domain')
    ->not->toUse(['Modules\DockScheduling\Http', 'Modules\DockScheduling\Models', 'Modules\DockScheduling\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the dock scheduling controllers keep no database facade and never reach into the domain services')
    ->expect('Modules\DockScheduling\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\DockScheduling\Domain\Services']);

arch('the dock scheduling enums are enums')
    ->expect('Modules\DockScheduling\Domain\Enums')
    ->toBeEnums();

arch('the dock scheduling models are final enterprise models')
    ->expect('Modules\DockScheduling\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the dock scheduling requests, resources and services are final')
    ->expect(['Modules\DockScheduling\Http\Requests', 'Modules\DockScheduling\Http\Resources', 'Modules\DockScheduling\Domain\Services', 'Modules\DockScheduling\Application\Services'])
    ->toBeFinal();

arch('the notification channels are an interface the platform implements')
    ->expect('Modules\DockScheduling\Application\Contracts')
    ->toBeInterfaces();

test('the dock scheduling controllers never validate inline and never take the bare request on a write', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/113_DockScheduling/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }

    // The public portal and kiosk take form requests, never the bare Request.
    expect((string) file_get_contents(dirname(__DIR__, 2).'/modules/113_DockScheduling/src/Http/Controllers/PublicDockController.php'))->not->toContain('Request $request');
});

test('every class of the dock scheduling module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/113_DockScheduling', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every table of the dock scheduling module carries a nullable tenant id and the milestones are append-only', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_11_20_000100_create_dock_scheduling_mod237_tables.php');
    $milestones = (string) file_get_contents(dirname(__DIR__, 2).'/modules/113_DockScheduling/src/Models/DwellTimeMilestone.php');

    expect(substr_count($migration, "foreignUuid('tenant_id')->nullable()"))->toBe(6)
        ->and(substr_count($migration, 'Schema::create('))->toBe(6)
        ->and($milestones)->toContain('static::updating')->and($milestones)->toContain('static::deleting');
});

test('the booking token is stored hashed, never in clear', function (): void {
    $links = (string) file_get_contents(dirname(__DIR__, 2).'/modules/113_DockScheduling/src/Application/Services/BookingLinkService.php');

    expect($links)->toContain("hash('sha256', \$token)")->and($links)->toContain('random_bytes(24)');
});

test('the public routes of the dock scheduling module are throttled and tenant-less', function (): void {
    $routes = (string) file_get_contents(dirname(__DIR__, 2).'/modules/113_DockScheduling/routes/api.php');

    expect($routes)->toContain("'throttle:'")->and($routes)->toContain("Route::prefix('api/v1/public')");
});
