<?php

declare(strict_types=1);
use Illuminate\Support\Arr;

arch('the supplier master value objects are pure: no framework, no models, no HTTP layer')
    ->expect('Modules\SupplierMaster\Domain')
    ->not->toUse(['Modules\SupplierMaster\Http', 'Modules\SupplierMaster\Models', 'Modules\SupplierMaster\Services', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the supplier master enums are enums')
    ->expect('Modules\SupplierMaster\Domain\Enums')
    ->toBeEnums();

arch('the supplier master models are final enterprise models')
    ->expect('Modules\SupplierMaster\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the supplier master requests and resources are final')
    ->expect(['Modules\SupplierMaster\Http\Requests', 'Modules\SupplierMaster\Http\Resources'])
    ->toBeFinal();

arch('the supplier master controllers keep no database facade')
    ->expect('Modules\SupplierMaster\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('procurement depends on the eligibility contract, never on the supplier master module')
    ->expect('Modules\Procurement')
    ->not->toUse('Modules\SupplierMaster');

arch('the enterprise packages never depend on the supplier master module')
    ->expect('Enterprise')
    ->not->toUse('Modules\SupplierMaster');

test('the supplier master controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/115_SupplierMaster/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('the three block stages call the eligibility guard', function (): void {
    $base = dirname(__DIR__, 2).'/modules/13_Procurement/src/Services/';

    foreach (['ProcurementService.php' => 'StageCreate', 'ProcurementApprovalService.php' => 'StageApprove', 'PurchaseOrderDispatchService.php' => 'StageIssue'] as $file => $stage) {
        expect((string) file_get_contents($base.$file))->toContain('SupplierEligibilityGuardInterface::'.$stage);
    }
});

test('every supplier master label seeded for the four locales exists in the backend dictionaries', function (): void {
    $keys = [];

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $dictionary = require dirname(__DIR__, 2)."/lang/{$locale}/supplier_master.php";
        $keys[$locale] = array_keys(Arr::dot($dictionary));
    }

    expect($keys['en'])->not->toBeEmpty()
        ->and($keys['it'])->toBe($keys['en'])
        ->and($keys['de'])->toBe($keys['en'])
        ->and($keys['fr'])->toBe($keys['en']);
});
