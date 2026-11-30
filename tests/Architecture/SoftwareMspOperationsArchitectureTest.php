<?php

declare(strict_types=1);

arch('the MSP domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\SoftwareMspOperations\Domain')
    ->not->toUse(['Modules\SoftwareMspOperations\Http', 'Modules\SoftwareMspOperations\Models', 'Modules\SoftwareMspOperations\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the MSP controllers keep no database facade')
    ->expect('Modules\SoftwareMspOperations\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the MSP enums are enums')
    ->expect('Modules\SoftwareMspOperations\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\SoftwareMspOperations\Domain\Enums\Concerns');

arch('the MSP models are final enterprise models')
    ->expect('Modules\SoftwareMspOperations\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the MSP requests and resources are final')
    ->expect(['Modules\SoftwareMspOperations\Http\Requests', 'Modules\SoftwareMspOperations\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\SoftwareMspOperations\Http\Requests\Concerns');

arch('the MSP value objects are immutable')
    ->expect('Modules\SoftwareMspOperations\Domain\ValueObjects')
    ->toBeReadonly();

test('the MSP controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/95_SoftwareMspOperations/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every post, put and patch endpoint of the MSP module uses a dedicated form request', function (): void {
    $source = (string) file_get_contents(dirname(__DIR__, 2).'/modules/95_SoftwareMspOperations/routes/api.php');

    preg_match_all("/Route::(post|put|patch)\('([^']+)', \[([A-Za-z]+)::class, '([A-Za-z]+)'\]\)/", $source, $routes, PREG_SET_ORDER);

    expect($routes)->not->toBeEmpty();

    foreach ($routes as [, , $uri, $controller, $method]) {
        $code = (string) file_get_contents(dirname(__DIR__, 2).'/modules/95_SoftwareMspOperations/src/Http/Controllers/'.$controller.'.php');

        preg_match('/function '.$method.'\(([^)]*)\)/', $code, $signature);

        expect($signature[1] ?? '')->toMatch('/Request\s+\$request/', "{$uri} ({$controller}::{$method}) has no form request");
    }
});

test('the hours ledger is append-only: its model refuses updates and deletes', function (): void {
    $source = (string) file_get_contents(dirname(__DIR__, 2).'/modules/95_SoftwareMspOperations/src/Models/TicketTimeDeduction.php');

    expect($source)->toContain('static::updating($refuse)')->and($source)->toContain('static::deleting($refuse)');
});

test('every class of the MSP module declares strict types and leaves no debugging call behind', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_SoftwareMspOperations', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            $code = (string) file_get_contents($file->getPathname());

            expect($code)->toContain('declare(strict_types=1);')->and($code)->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\(/');
        }
    }
});
