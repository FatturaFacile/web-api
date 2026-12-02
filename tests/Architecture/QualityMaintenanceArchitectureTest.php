<?php

declare(strict_types=1);

arch('the quality-maintenance domain is pure: no HTTP layer, no Eloquent models, no services, no database or facade')
    ->expect('Modules\QualityMaintenance\Domain')
    ->not->toUse([
        'Modules\QualityMaintenance\Http', 'Modules\QualityMaintenance\Models', 'Modules\QualityMaintenance\Services', 'Illuminate\Database', 'Illuminate\Support\Facades', 'Illuminate\Http',
    ]);

arch('the quality-maintenance domain does not depend on other modules or the platform')
    ->expect('Modules\QualityMaintenance\Domain')
    ->not->toUse(['Modules\Quality\Models', 'Modules\Quality\Services', 'Modules\AssetManagement', 'Modules\Inventory', 'App']);

arch('the quality-maintenance domain services are final')
    ->expect('Modules\QualityMaintenance\Domain\Services')
    ->toBeFinal();

arch('the quality-maintenance controllers keep no database facade and never reach the domain services or the models directly')
    ->expect('Modules\QualityMaintenance\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\QualityMaintenance\Domain\Services']);

arch('the quality-maintenance models are final enterprise models')
    ->expect('Modules\QualityMaintenance\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the quality-maintenance requests and resources are final')
    ->expect(['Modules\QualityMaintenance\Http\Requests', 'Modules\QualityMaintenance\Http\Resources'])
    ->toBeFinal()
    ->ignoring(['Modules\QualityMaintenance\Http\Requests\QmcRequest', 'Modules\QualityMaintenance\Http\Resources\QmcResource']);

arch('the quality-maintenance requests extend the module request base')
    ->expect('Modules\QualityMaintenance\Http\Requests')
    ->toExtend('Modules\QualityMaintenance\Http\Requests\QmcRequest')
    ->ignoring('Modules\QualityMaintenance\Http\Requests\QmcRequest');

arch('the platform and the foundation packages never depend on the quality-maintenance module')
    ->expect(['App', 'Enterprise'])
    ->not->toUse('Modules\QualityMaintenance');

arch('the quality and asset modules, which the module builds on, never depend on it')
    ->expect(['Modules\Quality\Models', 'Modules\Quality\Services', 'Modules\Quality\Http', 'Modules\AssetManagement'])
    ->not->toUse('Modules\QualityMaintenance');

test('the quality-maintenance controllers never validate inline and never touch the database facade', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/104_QualityMaintenance/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        expect($source)->not->toContain('->validate(')->and($source)->not->toContain('DB::');
    }
});

test('the quality-maintenance module code leaves no debug calls', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/104_QualityMaintenance/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (! $file->isFile() || $file->getExtension() !== 'php') {
            continue;
        }

        expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\(/');
    }
});
