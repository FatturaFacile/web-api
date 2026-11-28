<?php

declare(strict_types=1);

arch('the equine domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\EquineVertical\Domain')
    ->not->toUse(['Modules\EquineVertical\Http', 'Modules\EquineVertical\Models', 'Modules\EquineVertical\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the equine controllers keep no database facade')
    ->expect('Modules\EquineVertical\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the equine enums are enums')
    ->expect('Modules\EquineVertical\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\EquineVertical\Domain\Enums\Concerns');

arch('the equine models are final enterprise models')
    ->expect('Modules\EquineVertical\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the equine requests and resources are final')
    ->expect(['Modules\EquineVertical\Http\Requests', 'Modules\EquineVertical\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\EquineVertical\Http\Requests\Concerns');

arch('the equine commands are immutable value objects')
    ->expect('Modules\EquineVertical\Application\Commands')
    ->toBeReadonly();

test('the equine controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/92_EquineVertical/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the equine vertical declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/92_EquineVertical', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});
