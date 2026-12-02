<?php

declare(strict_types=1);

arch('the insurance domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\CorporateInsurance\Domain')
    ->not->toUse(['Modules\CorporateInsurance\Http', 'Modules\CorporateInsurance\Models', 'Modules\CorporateInsurance\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the insurance controllers keep no database facade')
    ->expect('Modules\CorporateInsurance\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the insurance controllers go through the application layer, never the domain services')
    ->expect('Modules\CorporateInsurance\Http\Controllers')
    ->not->toUse(['Modules\CorporateInsurance\Domain\Services']);

arch('the insurance enums are enums')
    ->expect('Modules\CorporateInsurance\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\CorporateInsurance\Domain\Enums\Concerns');

arch('the insurance models are final enterprise models')
    ->expect('Modules\CorporateInsurance\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the insurance requests and resources are final')
    ->expect(['Modules\CorporateInsurance\Http\Requests', 'Modules\CorporateInsurance\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\CorporateInsurance\Http\Requests\Concerns');

arch('the insurance domain services are final')
    ->expect('Modules\CorporateInsurance\Domain\Services')
    ->toBeFinal();

arch('the insurance module posts to the ledger only through the double-entry posting contract')
    ->expect('Modules\CorporateInsurance')
    ->not->toUse('Modules\GeneralLedger\Services\DoubleEntryPostingService');

test('the insurance controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/106_CorporateInsurance/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the insurance module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_CorporateInsurance', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every write endpoint of the insurance module uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/106_CorporateInsurance/src/Http/Controllers/*.php') ?: [] as $file) {
        // A POST, PUT or DELETE action that takes a body takes a FormRequest, never the bare Request.
        expect((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('every table of the insurance module carries a nullable tenant id and the audit columns', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_02_13_000100_create_corporate_insurance_mod225_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")
        ->and(substr_count($migration, 'Schema::create('))->toBe(6)
        ->and($migration)->toContain('$table->timestamps()')->toContain('$table->softDeletes()')->toContain("uuid('created_by')->nullable()")->toContain("uuid('updated_by')->nullable()");
});

test('the module keeps no text of its own: labels come from the translation seeder, not from the frontend files', function (): void {
    $seeder = (string) file_get_contents(dirname(__DIR__, 2).'/database/seeders/FrontendTranslationSeeder.php');

    expect($seeder)->toContain('CorporateInsuranceFrontendTranslations::all($locale)');
});

test('the module access key is registered with finance roles and the feature flag', function (): void {
    $permissions = (string) file_get_contents(dirname(__DIR__, 2).'/config/permissions.php');
    $features = (string) file_get_contents(dirname(__DIR__, 2).'/config/features.php');

    expect($permissions)->toContain("'corporate_insurance' => [")->and($features)->toContain("'corporate_insurance' =>");
});
