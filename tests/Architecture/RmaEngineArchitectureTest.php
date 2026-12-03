<?php

declare(strict_types=1);

arch('the RMA domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\RmaEngine\Domain')
    ->not->toUse(['Modules\RmaEngine\Http', 'Modules\RmaEngine\Models', 'Modules\RmaEngine\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the RMA controllers keep no database facade')
    ->expect('Modules\RmaEngine\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the RMA controllers never reach an adapter directly')
    ->expect('Modules\RmaEngine\Http\Controllers')
    ->not->toUse(['Modules\RmaEngine\Application\Adapters']);

arch('the RMA enums are enums')
    ->expect('Modules\RmaEngine\Domain\Enums')
    ->toBeEnums();

arch('the RMA models are final enterprise models')
    ->expect('Modules\RmaEngine\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the RMA requests, resources, commands, handlers and adapters are final')
    ->expect(['Modules\RmaEngine\Http\Requests', 'Modules\RmaEngine\Http\Resources', 'Modules\RmaEngine\Application\Commands', 'Modules\RmaEngine\Application\Handlers', 'Modules\RmaEngine\Application\Adapters', 'Modules\RmaEngine\Events'])
    ->toBeFinal();

arch('every RMA adapter implements a port')
    ->expect('Modules\RmaEngine\Application\Adapters\LocalReturnLabelGateway')->toImplement('Modules\RmaEngine\Application\Contracts\ReturnLabelGateway')
    ->and('Modules\RmaEngine\Application\Adapters\StockReturnInventoryGateway')->toImplement('Modules\RmaEngine\Application\Contracts\ReturnInventoryGateway')
    ->and('Modules\RmaEngine\Application\Adapters\InvoicingCreditNoteGateway')->toImplement('Modules\RmaEngine\Application\Contracts\CreditNoteGateway')
    ->and('Modules\RmaEngine\Application\Adapters\FiscalRetailPosReturnGateway')->toImplement('Modules\RmaEngine\Application\Contracts\PosReturnGateway')
    ->and('Modules\RmaEngine\Application\Adapters\TreasuryRefundPaymentGateway')->toImplement('Modules\RmaEngine\Application\Contracts\RefundPaymentGateway')
    ->and('Modules\RmaEngine\Application\Adapters\SalesOrderReplacementGateway')->toImplement('Modules\RmaEngine\Application\Contracts\ReplacementOrderGateway')
    ->and('Modules\RmaEngine\Application\Adapters\LoyaltyCardStoreCreditGateway')->toImplement('Modules\RmaEngine\Application\Contracts\StoreCreditGateway')
    ->and('Modules\RmaEngine\Application\Adapters\AccrualRevenueReversalGateway')->toImplement('Modules\RmaEngine\Application\Contracts\RevenueReversalGateway');

arch('the foundation packages never depend on the RMA module')
    ->expect('Enterprise')
    ->not->toUse('Modules\RmaEngine');

test('the RMA controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/112_RmaEngine/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the RMA module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/112_RmaEngine', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every write endpoint of the RMA module uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/112_RmaEngine/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        preg_match_all('/OA\\\\(Post|Put|Patch)\(path: \'([^\']+)\'.*?\n\s+public function (\w+)\(([^)]*)\)/s', $source, $matches, PREG_SET_ORDER);

        foreach ($matches as [, , , $method, $arguments]) {
            expect($arguments)->toContain('Request $request', basename($file).'::'.$method);
        }
    }
});

test('the RMA tables are tenant scoped and keep the audit trail', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_10_05_000100_create_rma_engine_mod089_tables.php');

    foreach (['rma_policies', 'rma_authorizations', 'rma_authorization_lines', 'rma_status_history', 'rma_inspection_logs', 'rma_linked_documents'] as $table) {
        expect($migration)->toContain("'{$table}'");
    }

    expect($migration)->toContain('tenant_id')->and($migration)->not->toContain('ILIKE')->and($migration)->not->toContain('jsonb');
});
