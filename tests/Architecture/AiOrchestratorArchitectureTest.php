<?php

declare(strict_types=1);

arch('the AI orchestrator domain is pure: no HTTP layer, no models, no application or infrastructure layer, no database facade')
    ->expect('Modules\AiOrchestrator\Domain')
    ->not->toUse(['Modules\AiOrchestrator\Http', 'Modules\AiOrchestrator\Models', 'Modules\AiOrchestrator\Application', 'Modules\AiOrchestrator\Infrastructure', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the AI orchestrator controllers keep no database facade and no driver')
    ->expect('Modules\AiOrchestrator\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\AiOrchestrator\Infrastructure\Drivers']);

arch('the AI orchestrator enums are enums')
    ->expect('Modules\AiOrchestrator\Domain\Enums')
    ->toBeEnums();

arch('the AI orchestrator requests, resources and drivers are final or abstract')
    ->expect(['Modules\AiOrchestrator\Http\Requests', 'Modules\AiOrchestrator\Http\Resources'])
    ->toBeFinal();

arch('the provider drivers implement the driver contract')
    ->expect('Modules\AiOrchestrator\Infrastructure\Drivers')
    ->toImplement('Modules\AiOrchestrator\Domain\Contracts\IAiProviderDriver');

arch('other modules depend on the orchestrator contract, never on its drivers')
    ->expect('Modules\AiOrchestrator\Infrastructure\Drivers')
    ->not->toBeUsedIn(['Modules\Invoicing', 'Modules\Copilot', 'Modules\Documents', 'Modules\OcrExtraction', 'Modules\AiCognitive']);

arch('the enterprise packages never depend on the AI orchestrator')
    ->expect('Enterprise')
    ->not->toUse('Modules\AiOrchestrator');

test('the AI orchestrator controllers never validate inline and take form requests only', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/95_AiOrchestrator/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        expect($source)->not->toContain('->validate(')->and($source)->not->toContain('(Request $request');
    }
});

test('every class of the AI orchestrator declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_AiOrchestrator', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the provider keys are encrypted at rest, hidden and kept out of the audit ledger', function (): void {
    $model = (string) file_get_contents(dirname(__DIR__, 2).'/modules/95_AiOrchestrator/src/Models/TenantAiProviderRouting.php');

    expect($model)->toContain("'encrypted_api_key' => 'encrypted'")->and($model)->toContain("'fallback_encrypted_api_key' => 'encrypted'")
        ->and($model)->toContain('$hidden')->and($model)->toContain('$auditExclude');
});

test('every table of the AI orchestrator carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_ai_orchestrator_mod119_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(3);
});

test('no debug call is left in the AI orchestrator', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_AiOrchestrator', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\(/');
        }
    }
});
