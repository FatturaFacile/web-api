<?php

declare(strict_types=1);

arch('the FX pricing domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\DynamicMultiCurrencyPricing\Domain')
    ->not->toUse(['Modules\DynamicMultiCurrencyPricing\Http', 'Modules\DynamicMultiCurrencyPricing\Models', 'Modules\DynamicMultiCurrencyPricing\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the FX pricing controllers keep no database facade')
    ->expect('Modules\DynamicMultiCurrencyPricing\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the FX pricing models are final enterprise models')
    ->expect('Modules\DynamicMultiCurrencyPricing\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the FX pricing requests, resources and domain services are final')
    ->expect(['Modules\DynamicMultiCurrencyPricing\Http\Requests', 'Modules\DynamicMultiCurrencyPricing\Http\Resources', 'Modules\DynamicMultiCurrencyPricing\Domain\Services'])
    ->toBeFinal()
    ->ignoring('Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns');

arch('the FX pricing enums are enums')
    ->expect('Modules\DynamicMultiCurrencyPricing\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns');

arch('the pricing module reaches the FX guard only through its contract')
    ->expect('Modules\Pricing')
    ->not->toUse('Modules\DynamicMultiCurrencyPricing');

test('the FX pricing controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/100_DynamicMultiCurrencyPricing/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the FX pricing module declares strict types', function (): void {
    $files = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/100_DynamicMultiCurrencyPricing/src', FilesystemIterator::SKIP_DOTS));

    foreach ($files as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});
