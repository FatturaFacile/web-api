<?php

declare(strict_types=1);

arch('the industrial IoT domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\IndustrialIot\Domain')
    ->not->toUse(['Modules\IndustrialIot\Http', 'Modules\IndustrialIot\Models', 'Modules\IndustrialIot\Application', 'Modules\IndustrialIot\Infrastructure', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the industrial IoT controllers keep no database facade')
    ->expect('Modules\IndustrialIot\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the industrial IoT controllers go through the application layer, never the domain services or the drivers')
    ->expect('Modules\IndustrialIot\Http\Controllers')
    ->not->toUse(['Modules\IndustrialIot\Domain\Services', 'Modules\IndustrialIot\Infrastructure']);

arch('the industrial IoT enums are enums')
    ->expect('Modules\IndustrialIot\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\IndustrialIot\Domain\Enums\Concerns');

arch('the industrial IoT models are final enterprise models')
    ->expect('Modules\IndustrialIot\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the industrial IoT requests and resources are final')
    ->expect(['Modules\IndustrialIot\Http\Requests', 'Modules\IndustrialIot\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\IndustrialIot\Http\Requests\Concerns');

arch('the industrial IoT domain services are final')
    ->expect('Modules\IndustrialIot\Domain\Services')
    ->toBeFinal();

arch('the protocol drivers implement the driver contract')
    ->expect('Modules\IndustrialIot\Infrastructure\Drivers')
    ->toImplement('Modules\IndustrialIot\Application\Contracts\IndustrialProtocolDriverInterface')
    ->ignoring(['Modules\IndustrialIot\Infrastructure\Drivers\NodeAddress', 'Modules\IndustrialIot\Infrastructure\Drivers\ProtocolDriverRegistry']);

arch('the compliance strategies implement the country contract')
    ->expect('Modules\IndustrialIot\Application\Compliance')
    ->toImplement('Modules\IndustrialIot\Domain\Contracts\Industry40TelemetryComplianceStrategyInterface');

test('the industrial IoT controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/107_IndustrialIot/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the industrial IoT module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/107_IndustrialIot'));

    foreach ($iterator as $file) {
        if ($file->isFile() && $file->getExtension() === 'php' && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the industrial IoT module leaves no debugging call behind', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/107_IndustrialIot'));

    foreach ($iterator as $file) {
        if ($file->isFile() && $file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\(/');
        }
    }
});
