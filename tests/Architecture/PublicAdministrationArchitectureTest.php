<?php

declare(strict_types=1);

arch('the public administration domain is pure: no HTTP layer, no Eloquent models, no application layer, no database and no facade of infrastructure')
    ->expect('Modules\PublicAdministration\Domain')
    ->not->toUse([
        'Modules\PublicAdministration\Http',
        'Modules\PublicAdministration\Models',
        'Modules\PublicAdministration\Application',
        'Illuminate\Database',
        'Illuminate\Support\Facades',
    ]);

arch('the public administration controllers keep no database facade')
    ->expect('Modules\PublicAdministration\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the public administration enums are enums')
    ->expect('Modules\PublicAdministration\Domain\Enums')
    ->toBeEnums();

arch('the public administration models are final enterprise models')
    ->expect('Modules\PublicAdministration\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the public administration requests and resources are final')
    ->expect(['Modules\PublicAdministration\Http\Requests', 'Modules\PublicAdministration\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\PublicAdministration\Http\Requests\Concerns');

arch('the public administration controllers are final')
    ->expect('Modules\PublicAdministration\Http\Controllers')
    ->toBeFinal()
    ->ignoring('Modules\PublicAdministration\Http\Controllers\Concerns');

arch('the public administration domain services and exceptions are final')
    ->expect(['Modules\PublicAdministration\Domain\Services', 'Modules\PublicAdministration\Domain\Exceptions'])
    ->toBeFinal();

arch('the public administration value objects are final and readonly')
    ->expect(['Modules\PublicAdministration\Domain\ValueObjects', 'Modules\PublicAdministration\Application\DTOs'])
    ->toBeFinal()
    ->toBeReadonly();

arch('the public administration application services are final')
    ->expect('Modules\PublicAdministration\Application\Services')
    ->toBeFinal();

arch('the public administration contracts are interfaces')
    ->expect('Modules\PublicAdministration\Application\Contracts')
    ->toBeInterfaces();

arch('the public administration policy and rules are final')
    ->expect(['Modules\PublicAdministration\Policies', 'Modules\PublicAdministration\Rules'])
    ->toBeFinal();

/**
 * @return list<string>
 */
function paArchFiles(string $folder, string $extension = 'php'): array
{
    $root = dirname(__DIR__, 2).'/'.$folder;
    $files = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator($root, FilesystemIterator::SKIP_DOTS)) as $file) {
        if ($file->isFile() && $file->getExtension() === $extension) {
            $files[] = $file->getPathname();
        }
    }

    return $files;
}

test('the public administration controllers never validate inline', function (): void {
    foreach (paArchFiles('modules/100_PublicAdministration/src/Http/Controllers') as $file) {
        expect((string) file_get_contents($file))
            ->not->toContain('$request->validate(')
            ->not->toContain('request()->validate(')
            ->not->toContain('Validator::make(')
            ->not->toContain('->validateWithBag(');
    }
});

test('every write endpoint of the public administration uses a form request', function (): void {
    foreach (paArchFiles('modules/100_PublicAdministration/src/Http/Controllers') as $file) {
        // A body is read through a FormRequest, never through the bare Request.
        expect((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every class of the public administration module declares strict types', function (): void {
    $files = paArchFiles('modules/100_PublicAdministration');

    expect($files)->not->toBeEmpty();

    foreach ($files as $file) {
        expect((string) file_get_contents($file))->toContain('declare(strict_types=1);');
    }
});

test('the module leaves no debugging call behind', function (): void {
    foreach (paArchFiles('modules/100_PublicAdministration') as $file) {
        expect((string) file_get_contents($file))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\(/');
    }
});

test('the module and its migrations use no SQL of one engine only', function (): void {
    $sources = [
        ...paArchFiles('modules/100_PublicAdministration'),
        dirname(__DIR__, 2).'/database/migrations/2028_02_06_000100_add_public_administration_fields.php',
        dirname(__DIR__, 2).'/database/migrations/2028_02_06_000200_create_ipa_registry_and_nso_order_tables.php',
    ];

    foreach ($sources as $file) {
        expect((string) file_get_contents($file))
            ->not->toContain('ILIKE')
            ->not->toContain('::jsonb')
            ->not->toContain('DISTINCT ON')
            ->not->toContain('jsonb(');
    }
});

test('every table of the module carries a nullable tenant id and a soft delete', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_02_06_000200_create_ipa_registry_and_nso_order_tables.php');

    expect(substr_count($migration, 'Schema::create('))->toBe(4)
        ->and(substr_count($migration, "foreignUuid('tenant_id')->nullable()"))->toBe(4)
        ->and(substr_count($migration, '$table->softDeletes();'))->toBe(4);
});

test('only the signed webhook of the access point is routed outside the session of a user', function (): void {
    $routes = (string) file_get_contents(dirname(__DIR__, 2).'/modules/100_PublicAdministration/routes/api.php');

    expect(substr_count($routes, "->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:invoicing'])"))->toBe(1)
        ->and(substr_count($routes, "->middleware(['api', 'throttle:120,1'])"))->toBe(1)
        ->and(substr_count($routes, 'Route::post('))->toBeGreaterThan(1);
});

test('the webhook refuses a call without a valid signature before it reads the document', function (): void {
    $request = (string) file_get_contents(dirname(__DIR__, 2).'/modules/100_PublicAdministration/src/Http/Requests/NsoWebhookRequest.php');

    expect($request)->toContain('hash_equals(hash_hmac(\'sha256\'')->toContain('$secret !== \'\'');
});

test('the module is registered with the application', function (): void {
    $providers = (string) file_get_contents(dirname(__DIR__, 2).'/bootstrap/providers.php');

    expect($providers)->toContain('Modules\PublicAdministration\Providers\PublicAdministrationServiceProvider');
});
