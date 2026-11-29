<?php

declare(strict_types=1);

arch('the pool wellness domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\PoolWellness\Domain')
    ->not->toUse(['Modules\PoolWellness\Http', 'Modules\PoolWellness\Models', 'Modules\PoolWellness\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the pool wellness controllers keep no database facade')
    ->expect('Modules\PoolWellness\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the pool wellness enums are enums')
    ->expect('Modules\PoolWellness\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\PoolWellness\Domain\Enums\Concerns');

arch('the pool wellness models are final enterprise models')
    ->expect('Modules\PoolWellness\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the pool wellness requests and resources are final')
    ->expect(['Modules\PoolWellness\Http\Requests', 'Modules\PoolWellness\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\PoolWellness\Http\Requests\Concerns');

arch('the pool wellness commands are immutable value objects')
    ->expect('Modules\PoolWellness\Application\Commands')
    ->toBeReadonly();

arch('the pool wellness value objects and events are immutable')
    ->expect(['Modules\PoolWellness\Domain\ValueObjects', 'Modules\PoolWellness\Events'])
    ->toBeReadonly();

arch('the four use cases of the vertical are actions of the application layer')
    ->expect('Modules\PoolWellness\Application\Actions')
    ->toBeClasses()
    ->toBeFinal()
    ->toHaveSuffix('Action');

arch('the vertical never reaches into another module: stock goes through the van stock gateway')
    ->expect('Modules\PoolWellness')
    ->not->toUse(['Modules\Inventory', 'Modules\Invoicing', 'Modules\Crm']);

test('the pool wellness controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/93_PoolWellness/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every post, put and patch endpoint of the vertical uses a dedicated form request', function (): void {
    $source = (string) file_get_contents(dirname(__DIR__, 2).'/modules/93_PoolWellness/routes/api.php');

    preg_match_all("/Route::(post|put|patch)\('([^']+)', \[([A-Za-z]+)::class, '([A-Za-z]+)'\]\)/", $source, $routes, PREG_SET_ORDER);

    expect($routes)->not->toBeEmpty();

    foreach ($routes as [, , $uri, $controller, $method]) {
        $code = (string) file_get_contents(dirname(__DIR__, 2).'/modules/93_PoolWellness/src/Http/Controllers/'.$controller.'.php');

        preg_match('/function '.$method.'\(([^)]*)\)/', $code, $signature);

        expect($signature[1] ?? '')->toMatch('/Request\s+\$request/', "{$uri} ({$controller}::{$method}) has no form request");
    }
});

test('every class of the pool wellness vertical declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/93_PoolWellness', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the pool wellness vertical leaves no debugging call behind', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/93_PoolWellness', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\(/');
        }
    }
});
