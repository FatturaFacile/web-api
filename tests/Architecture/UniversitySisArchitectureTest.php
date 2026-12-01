<?php

declare(strict_types=1);

arch('the university domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\UniversitySis\Domain')
    ->not->toUse(['Modules\UniversitySis\Http', 'Modules\UniversitySis\Models', 'Modules\UniversitySis\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the university controllers keep no database facade')
    ->expect('Modules\UniversitySis\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the university enums are enums')
    ->expect('Modules\UniversitySis\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\UniversitySis\Domain\Enums\Concerns');

arch('the university models are final enterprise models')
    ->expect('Modules\UniversitySis\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the university requests and resources are final')
    ->expect(['Modules\UniversitySis\Http\Requests', 'Modules\UniversitySis\Http\Resources'])
    ->toBeFinal();

arch('the university commands are immutable value objects')
    ->expect('Modules\UniversitySis\Application\Commands')
    ->toBeReadonly();

test('the university controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/97_UniversitySis/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the university module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/97_UniversitySis', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the university module has no debug calls', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/97_UniversitySis', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\s*\(/');
        }
    }
});
