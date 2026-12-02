<?php

declare(strict_types=1);

arch('the MPS domain is pure: no application, infrastructure or presentation layer, no database')
    ->expect('Modules\MasterProductionSchedule\Domain')
    ->not->toUse([
        'Modules\MasterProductionSchedule\Application',
        'Modules\MasterProductionSchedule\Infrastructure',
        'Modules\MasterProductionSchedule\Presentation',
        'Illuminate\Database',
        'Illuminate\Support\Facades\DB',
        'Illuminate\Http',
    ])
    ->ignoring('Modules\MasterProductionSchedule\Domain\Events');

arch('the MPS controllers keep no database facade, no Eloquent model and never reach into the domain services')
    ->expect('Modules\MasterProductionSchedule\Presentation\Http\Controllers')
    ->not->toUse([
        'Illuminate\Support\Facades\DB',
        'Modules\MasterProductionSchedule\Infrastructure',
        'Modules\MasterProductionSchedule\Domain\Services',
    ]);

arch('the MPS enums are enums')
    ->expect('Modules\MasterProductionSchedule\Domain\Enums')
    ->toBeEnums();

arch('the MPS ports are interfaces')
    ->expect('Modules\MasterProductionSchedule\Domain\Contracts')
    ->toBeInterfaces();

arch('the MPS handlers, services, adapters, models, requests and resources are final')
    ->expect([
        'Modules\MasterProductionSchedule\Application\Handlers',
        'Modules\MasterProductionSchedule\Application\Services',
        'Modules\MasterProductionSchedule\Application\Commands',
        'Modules\MasterProductionSchedule\Application\Queries',
        'Modules\MasterProductionSchedule\Domain\Services',
        'Modules\MasterProductionSchedule\Domain\ValueObjects',
        'Modules\MasterProductionSchedule\Infrastructure\Adapters',
        'Modules\MasterProductionSchedule\Infrastructure\Models',
        'Modules\MasterProductionSchedule\Presentation\Http\Requests',
        'Modules\MasterProductionSchedule\Presentation\Http\Resources',
    ])
    ->toBeFinal();

arch('the MPS adapters are named after the port role they play')
    ->expect('Modules\MasterProductionSchedule\Infrastructure\Adapters')
    ->toHaveSuffix('Adapter');

arch('the MPS models extend the enterprise base model')
    ->expect('Modules\MasterProductionSchedule\Infrastructure\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the enterprise packages never depend on the MPS module')
    ->expect('Enterprise')
    ->not->toUse('Modules\MasterProductionSchedule');

test('the MPS controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/97_MasterProductionSchedule/src/Presentation/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every MPS route is behind authentication and the tenant middleware', function (): void {
    $source = (string) file_get_contents(dirname(__DIR__, 2).'/modules/97_MasterProductionSchedule/routes/api.php');

    expect($source)->toContain("'auth:sanctum', 'tenant'")->and($source)->toContain('module.access:mps_planning')->and($source)->toContain('module.access:mps_release');
});
