<?php

declare(strict_types=1);

arch('the Aruba domain is pure: no HTTP layer, no models, no application layer and no database facade')
    ->expect('Modules\ArubaEInvoicing\Domain')
    ->not->toUse(['Modules\ArubaEInvoicing\Http', 'Modules\ArubaEInvoicing\Models', 'Modules\ArubaEInvoicing\Application', 'Illuminate\Support\Facades\DB']);

arch('the Aruba controllers keep no database facade')
    ->expect('Modules\ArubaEInvoicing\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the Aruba enums are enums')
    ->expect('Modules\ArubaEInvoicing\Domain\Enums')
    ->toBeEnums();

arch('the Aruba models are final enterprise models')
    ->expect('Modules\ArubaEInvoicing\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the Aruba requests and resources are final')
    ->expect(['Modules\ArubaEInvoicing\Http\Requests', 'Modules\ArubaEInvoicing\Http\Resources'])
    ->toBeFinal();

test('the Aruba controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/120_ArubaEInvoicing/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('the Aruba module is the only code that talks to the Aruba hosts', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/{[0-9]*}/src/{*.php,*/*.php,*/*/*.php}', GLOB_BRACE) ?: [] as $file) {
        if (str_contains($file, '120_ArubaEInvoicing') || str_contains($file, 'ArubaGateway')) {
            continue;
        }

        expect((string) file_get_contents($file))->not->toContain('fatturazioneelettronica.aruba.it');
    }
});
