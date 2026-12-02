<?php

declare(strict_types=1);

arch('the FX hedging domain is pure: no HTTP layer, no models and no application layer')
    ->expect('Modules\FxHedgingTreasury\Domain')
    ->not->toUse(['Modules\FxHedgingTreasury\Http', 'Modules\FxHedgingTreasury\Models', 'Modules\FxHedgingTreasury\Application', 'Illuminate\Support\Facades\DB']);

arch('the FX hedging controllers keep no database facade')
    ->expect('Modules\FxHedgingTreasury\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the FX hedging enums are enums')
    ->expect('Modules\FxHedgingTreasury\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\FxHedgingTreasury\Domain\Enums\Concerns');

arch('the FX hedging models are final enterprise models')
    ->expect('Modules\FxHedgingTreasury\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the FX hedging requests and resources are final')
    ->expect(['Modules\FxHedgingTreasury\Http\Requests', 'Modules\FxHedgingTreasury\Http\Resources'])
    ->toBeFinal();

arch('the compliance strategies implement the strategy contract')
    ->expect(['Modules\FxHedgingTreasury\Domain\Compliance\ChEstvSafeHarbourInterestFer27Strategy', 'Modules\FxHedgingTreasury\Domain\Compliance\ItOic32StrumentiFinanziariDerivatiStrategy'])
    ->toImplement('Modules\FxHedgingTreasury\Domain\Compliance\TreasuryHedgingComplianceStrategyInterface');

test('the FX hedging controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/106_FxHedgingTreasury/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the FX hedging module declares strict types', function (): void {
    $files = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_FxHedgingTreasury', FilesystemIterator::SKIP_DOTS));

    foreach ($files as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('no debug call is left in the FX hedging module', function (): void {
    $files = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/106_FxHedgingTreasury', FilesystemIterator::SKIP_DOTS));

    foreach ($files as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|var_dump|print_r|ray)\(/');
        }
    }
});
