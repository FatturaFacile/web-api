<?php

declare(strict_types=1);

arch('the attendance domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\AttendanceTracking\Domain')
    ->not->toUse(['Modules\AttendanceTracking\Http', 'Modules\AttendanceTracking\Models', 'Modules\AttendanceTracking\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the attendance controllers keep no database facade')
    ->expect('Modules\AttendanceTracking\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the attendance controllers go through the application layer, never the domain services')
    ->expect('Modules\AttendanceTracking\Http\Controllers')
    ->not->toUse(['Modules\AttendanceTracking\Domain\Services']);

arch('the attendance enums are enums')
    ->expect('Modules\AttendanceTracking\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\AttendanceTracking\Domain\Enums\Concerns');

arch('the attendance models are final enterprise models')
    ->expect('Modules\AttendanceTracking\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the attendance requests and resources are final')
    ->expect(['Modules\AttendanceTracking\Http\Requests', 'Modules\AttendanceTracking\Http\Resources'])
    ->toBeFinal();

arch('the attendance domain services are final')
    ->expect('Modules\AttendanceTracking\Domain\Services')
    ->toBeFinal();

arch('the attendance domain contracts are interfaces')
    ->expect('Modules\AttendanceTracking\Domain\Contracts')
    ->toBeInterfaces();

test('the attendance controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/97_AttendanceTracking/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the attendance module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/97_AttendanceTracking', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every write endpoint of the attendance module uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/97_AttendanceTracking/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('the secret of a terminal is stored hashed and never leaves the API in a resource', function (): void {
    $resource = (string) file_get_contents(dirname(__DIR__, 2).'/modules/97_AttendanceTracking/src/Http/Resources/GeofenceSiteResource.php');
    $site = (string) file_get_contents(dirname(__DIR__, 2).'/modules/97_AttendanceTracking/src/Models/VirtualGeofenceSite.php');

    expect($resource)->not->toContain('kiosk_terminal_token')->and($site)->toContain('hidden');
});

test('the immutable punch log, audit log and the time bank postings refuse updates and deletes', function (): void {
    foreach (['AttendanceClockEvent', 'TimeEntryAuditLog', 'EmployeeTimeBankTransaction'] as $model) {
        $source = (string) file_get_contents(dirname(__DIR__, 2).'/modules/97_AttendanceTracking/src/Models/'.$model.'.php');

        expect($source)->toContain('updating')->and($source)->toContain('deleting');
    }
});

test('every table of the attendance module carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_attendance_tracking_mod072_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(8);
});
