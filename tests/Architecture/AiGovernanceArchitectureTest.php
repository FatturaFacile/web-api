<?php

declare(strict_types=1);

arch('the AI governance domain is pure: no HTTP layer, models, application layer, database or cache')
    ->expect('Modules\AiGovernance\Domain')
    ->not->toUse(['Modules\AiGovernance\Http', 'Modules\AiGovernance\Models', 'Modules\AiGovernance\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB', 'Illuminate\Support\Facades\Cache', 'Illuminate\Support\Facades\Http'])
    ->ignoring('Modules\AiGovernance\Domain\Exceptions');

arch('the AI governance controllers keep no database facade and never reach the domain services')
    ->expect('Modules\AiGovernance\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\AiGovernance\Domain\Services']);

arch('the AI governance enums are enums')
    ->expect('Modules\AiGovernance\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\AiGovernance\Domain\Enums\Concerns');

arch('the AI governance models are final')
    ->expect('Modules\AiGovernance\Models')
    ->toBeFinal();

arch('the AI governance requests and resources are final')
    ->expect(['Modules\AiGovernance\Http\Requests', 'Modules\AiGovernance\Http\Resources'])
    ->toBeFinal();

arch('the provider adapters implement the unified client contract')
    ->expect('Modules\AiGovernance\Infrastructure\Llm')
    ->classes->toImplement('Modules\AiGovernance\Application\Contracts\LlmProviderClientInterface')
    ->ignoring(['Modules\AiGovernance\Infrastructure\Llm\LlmProviderFactory']);

arch('the platform packages never depend on the AI governance module')
    ->expect('Enterprise')
    ->not->toUse('Modules\AiGovernance');

test('the AI governance controllers never validate inline and every write takes a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/112_AiGovernance/src/Http/Controllers/*.php') ?: [] as $file) {
        $code = (string) file_get_contents($file);

        expect($code)->not->toContain('->validate(')->not->toContain('(Request $request');
    }
});

test('every class of the AI governance module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/112_AiGovernance', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('no debug call is left in the AI governance module', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/112_AiGovernance', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\(/');
        }
    }
});

test('the provider key is encrypted and hidden, the register and ledger are never soft deleted', function (): void {
    $routing = (string) file_get_contents(dirname(__DIR__, 2).'/modules/112_AiGovernance/src/Models/TenantLlmRoutingPolicy.php');
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_ai_governance_mod208_tables.php');

    expect($routing)->toContain("'encrypted_api_key' => 'encrypted'")->toContain("protected \$hidden = ['encrypted_api_key']")
        ->and(substr_count($migration, 'Schema::create('))->toBe(6)
        ->and($migration)->not->toContain('->jsonb(');

    $audit = (string) file_get_contents(dirname(__DIR__, 2).'/modules/112_AiGovernance/src/Models/AiAuditLog.php');

    expect($audit)->not->toContain('SoftDeletes');
});
