<?php

declare(strict_types=1);

arch('the private security domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\PrivateSecurityVigilance\Domain')
    ->not->toUse(['Modules\PrivateSecurityVigilance\Http', 'Modules\PrivateSecurityVigilance\Models', 'Modules\PrivateSecurityVigilance\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the private security controllers keep no database facade')
    ->expect('Modules\PrivateSecurityVigilance\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the private security enums are enums')
    ->expect('Modules\PrivateSecurityVigilance\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\PrivateSecurityVigilance\Domain\Enums\Concerns');

arch('the private security models are final enterprise models')
    ->expect('Modules\PrivateSecurityVigilance\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the private security requests and resources are final')
    ->expect(['Modules\PrivateSecurityVigilance\Http\Requests', 'Modules\PrivateSecurityVigilance\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\PrivateSecurityVigilance\Http\Requests\Concerns');

test('the private security controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/95_PrivateSecurityVigilance/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the private security vertical declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_PrivateSecurityVigilance', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the scan log is immutable and the models never expose a guard relation named like the Eloquent method', function (): void {
    $scan = (string) file_get_contents(dirname(__DIR__, 2).'/modules/95_PrivateSecurityVigilance/src/Models/NfcCheckpointScan.php');

    expect($scan)->toContain('scan_log_is_immutable');

    foreach (glob(dirname(__DIR__, 2).'/modules/95_PrivateSecurityVigilance/src/Models/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toMatch('/function guard\(\)/');
    }
});
