<?php

declare(strict_types=1);

arch('the fiscal printers domain knows no HTTP layer, no application layer, no infrastructure and no database facade')
    ->expect('Modules\FiscalPrinters\Domain')
    ->not->toUse(['Modules\FiscalPrinters\Http', 'Modules\FiscalPrinters\Application', 'Modules\FiscalPrinters\Infrastructure', 'Illuminate\Support\Facades\DB', 'Illuminate\Http']);

arch('the protocol builders and terminal adapters never touch the database')
    ->expect(['Modules\FiscalPrinters\Infrastructure\Protocols', 'Modules\FiscalPrinters\Infrastructure\Terminals'])
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\FiscalPrinters\Models\FiscalReceiptEmission', 'Modules\FiscalPrinters\Models\DailyCorrispettiviClosure']);

arch('the fiscal printers controllers keep no database facade and no domain services')
    ->expect('Modules\FiscalPrinters\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\FiscalPrinters\Domain\Services']);

arch('the fiscal printers enums are enums')
    ->expect('Modules\FiscalPrinters\Domain\Enums')
    ->toBeEnums();

arch('the fiscal printers models are final enterprise models')
    ->expect('Modules\FiscalPrinters\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the fiscal printers requests and resources are final')
    ->expect(['Modules\FiscalPrinters\Http\Requests', 'Modules\FiscalPrinters\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\FiscalPrinters\Http\Requests\Concerns');

arch('the country strategies implement the compliance contract')
    ->expect('Modules\FiscalPrinters\Domain\Strategies')
    ->toBeFinal()
    ->toImplement('Modules\FiscalPrinters\Domain\Contracts\PosFiscalComplianceStrategy');

arch('the protocol builders implement the protocol contract')
    ->expect('Modules\FiscalPrinters\Infrastructure\Protocols')
    ->toImplement('Modules\FiscalPrinters\Domain\Contracts\FiscalProtocolBuilder');

test('the fiscal printers controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/120_FiscalPrinters/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(')->not->toContain('(Request $request');
    }
});

test('every class of the fiscal printers module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/120_FiscalPrinters', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the driver credentials and the terminal payments keep their secrets', function (): void {
    $device = (string) file_get_contents(dirname(__DIR__, 2).'/modules/120_FiscalPrinters/src/Models/FiscalPrinterDevice.php');
    $resource = (string) file_get_contents(dirname(__DIR__, 2).'/modules/120_FiscalPrinters/src/Http/Resources/PaymentTerminalTransactionResource.php');

    expect($device)->toContain("'driver_config_encrypted' => 'encrypted:array'")->toContain("\$hidden = ['driver_config_encrypted']")
        ->and($resource)->not->toContain('raw_request')->not->toContain('raw_response');
});
