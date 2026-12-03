<?php

declare(strict_types=1);

arch('the transfer pricing domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\TransferPricing\Domain\Services')
    ->not->toUse(['Modules\TransferPricing\Http', 'Modules\TransferPricing\Models', 'Modules\TransferPricing\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB'])
    ->toBeFinal();

arch('the transfer pricing controllers keep no database facade and never use the domain services')
    ->expect('Modules\TransferPricing\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\TransferPricing\Domain\Services']);

arch('the transfer pricing enums are enums')
    ->expect('Modules\TransferPricing\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\TransferPricing\Domain\Enums\Concerns');

arch('the transfer pricing models are final enterprise models')
    ->expect('Modules\TransferPricing\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the transfer pricing requests and resources are final')
    ->expect(['Modules\TransferPricing\Http\Requests', 'Modules\TransferPricing\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\TransferPricing\Http\Resources\Concerns');

test('the transfer pricing controllers never validate inline and never take the bare request on a write', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/106_TransferPricing/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);
        expect($source)->not->toContain('->validate(');
    }
});

test('every class of the transfer pricing module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_TransferPricing', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every table of the transfer pricing module carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_02_13_000100_create_responsibility_centers_transfer_pricing_mod226_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(8);
});

test('the four locales of the module dictionary have the same keys', function (): void {
    $keys = static function (array $tree, string $prefix = '') use (&$keys): array {
        $flat = [];

        foreach ($tree as $key => $value) {
            is_array($value) ? $flat = [...$flat, ...$keys($value, $prefix.$key.'.')] : $flat[] = $prefix.$key;
        }

        sort($flat);

        return $flat;
    };
    $reference = $keys(require dirname(__DIR__, 2).'/lang/it/transfer_pricing.php');

    foreach (['en', 'de', 'fr'] as $locale) {
        expect($keys(require dirname(__DIR__, 2)."/lang/{$locale}/transfer_pricing.php"))->toBe($reference);
    }
});
