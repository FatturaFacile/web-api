<?php

declare(strict_types=1);

arch('the print designer domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\PrintDesigner\Domain')
    ->not->toUse(['Modules\PrintDesigner\Http', 'Modules\PrintDesigner\Models', 'Modules\PrintDesigner\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the print designer controllers keep no database facade')
    ->expect('Modules\PrintDesigner\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the print designer enums are enums')
    ->expect('Modules\PrintDesigner\Domain\Enums')
    ->toBeEnums();

arch('the print designer models are final enterprise models')
    ->expect('Modules\PrintDesigner\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the print designer requests and resources are final')
    ->expect(['Modules\PrintDesigner\Http\Requests', 'Modules\PrintDesigner\Http\Resources'])
    ->toBeFinal();

arch('the print designer domain services are final')
    ->expect('Modules\PrintDesigner\Domain\Services')
    ->toBeFinal();

arch('the enterprise packages never depend on the print designer')
    ->expect('Enterprise')
    ->not->toUse('Modules\PrintDesigner');

test('the print designer controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/111_PrintDesigner/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(')->and((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every class of the print designer declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/111_PrintDesigner', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the expression engine never evaluates code', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/111_PrintDesigner/src/Domain/Services/Expression/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        foreach (['eval(', 'create_function', 'call_user_func', 'assert('] as $forbidden) {
            expect($source)->not->toContain($forbidden);
        }
    }
});
