<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\AccountMap;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;
use Modules\SandboxProvisioning\Seeding\Domains\Support\Identifiers;

/**
 * The company bank accounts linked to their ledger accounts and the opening balance entry of the first day of the history: bank balances, fixed assets and
 * the stock valued by the catalog on the debit side; share capital, bank loan and reserves on the credit side. There are no open items before the history.
 */
final class BankingDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'banking';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $ledger = DemoLedger::of($context);
        $ch = $context->isSwiss();
        $tenantId = $context->tenantId();
        $profile = (array) ($context->blueprint->company_profile ?? []);

        $mainBalance = $ch ? 210_000.0 : 185_000.0;
        $fxBalance = $ch ? 31_500.0 : 0.0;

        $accounts = [[
            'id' => $context->id('bank-account-main'),
            'tenant_id' => $tenantId,
            'bank_name' => $ch ? 'Banca dello Stato del Cantone Ticino (demo)' : 'Banca Meneghina S.p.A. (demo)',
            'iban' => (string) ($profile['iban'] ?? $context->tenant->iban),
            'qr_iban' => $ch ? (string) ($profile['qr_iban'] ?? $context->tenant->qr_iban) : null,
            'bic_swift' => $ch ? 'BSCTCH22XXX' : 'BMENITMMXXX',
            'currency' => $context->currency(),
            'current_balance' => $mainBalance,
            'opening_balance' => $mainBalance,
            'available_balance' => $mainBalance,
            'is_default' => true,
            'branch_name' => $ch ? 'Lugano Centro' : 'Milano Duomo',
            'account_number' => $ch ? '1623-8529.57' : '000000123456',
            'account_type' => 'checking',
            'gl_account_id' => $ledger->account(AccountMap::code($context, 'bank')),
            'overdraft_limit' => 0,
            'credit_line_limit' => $ch ? 100_000 : 150_000,
            'is_active' => true,
            'qr_iid' => $ch ? '31999' : null,
            'preferred_pain_version' => $ch ? 'pain.001.001.09.ch.03' : 'pain.001.001.03',
        ]];
        $context->put('bank.main', $accounts[0]['id']);
        $context->put('bank.main.iban', $accounts[0]['iban']);

        if ($ch) {
            $fxIban = Identifiers::swissIban('00762', '162385295800');
            $accounts[] = [
                'id' => $context->id('bank-account-eur'),
                'tenant_id' => $tenantId,
                'bank_name' => 'Banca dello Stato del Cantone Ticino (demo)',
                'iban' => $fxIban,
                'bic_swift' => 'BSCTCH22XXX',
                'currency' => 'EUR',
                'current_balance' => 33_500,
                'opening_balance' => 33_500,
                'available_balance' => 33_500,
                'is_default' => false,
                'branch_name' => 'Lugano Centro',
                'account_type' => 'checking',
                'gl_account_id' => $ledger->account(AccountMap::code($context, 'bank_fx')),
                'is_active' => true,
            ];
            $context->put('bank.eur', $accounts[1]['id']);
            $context->put('bank.eur.iban', $fxIban);
        }

        $stock = (array) $context->get('stock_value', []);
        $debits = [
            ['account' => AccountMap::code($context, 'bank'), 'debit' => $mainBalance, 'description' => 'Saldo banca'],
            ['account' => AccountMap::code($context, 'machinery'), 'debit' => $ch ? 520_000.0 : 410_000.0, 'description' => 'Macchinari e impianti'],
            ['account' => AccountMap::code($context, 'furniture'), 'debit' => $ch ? 38_000.0 : 26_000.0, 'description' => 'Mobili e arredi'],
            ['account' => AccountMap::code($context, 'it_equipment'), 'debit' => $ch ? 24_000.0 : 18_000.0, 'description' => 'Macchine d\'ufficio e informatica'],
            ['account' => AccountMap::code($context, 'inventory_goods'), 'debit' => round((float) ($stock['finished'] ?? 0), 2), 'description' => 'Prodotti finiti'],
            ['account' => AccountMap::code($context, 'inventory_materials'), 'debit' => round((float) (($stock['raw'] ?? 0) + ($stock['consumable'] ?? 0)), 2), 'description' => 'Materie prime e materiali di consumo'],
        ];
        if ($fxBalance > 0) {
            $debits[] = ['account' => AccountMap::code($context, 'bank_fx'), 'debit' => $fxBalance, 'description' => 'Saldo banca EUR'];
        }

        // Accumulated depreciation of the existing fixed assets reduces them on the asset side (booked as a credit on its own account).
        $accumulated = $ch ? 210_000.0 : 160_000.0;
        $loan = $ch ? 300_000.0 : 250_000.0;
        $capital = $ch ? 500_000.0 : 200_000.0;
        $totalDebit = array_sum(array_map(static fn (array $l): float => (float) $l['debit'], $debits));
        $reserves = round($totalDebit - $accumulated - $loan - $capital, 2);

        $lines = $debits;
        $lines[] = ['account' => AccountMap::code($context, 'accum_depreciation'), 'credit' => $accumulated, 'description' => 'Fondo ammortamento'];
        $lines[] = ['account' => AccountMap::code($context, 'loan'), 'credit' => $loan, 'description' => 'Finanziamento bancario a lungo termine'];
        $lines[] = ['account' => AccountMap::code($context, 'capital'), 'credit' => $capital, 'description' => 'Capitale sociale'];
        $lines[] = ['account' => AccountMap::code($context, 'reserves'), 'credit' => $reserves, 'description' => 'Riserve e utili portati a nuovo'];

        $ledger->post($context->historyStart(), 'Saldi di apertura', $lines, 'opening_balance', $context->id('opening-balance'), 'OPEN-'.$context->historyStart()->format('Y'));

        return DemoDb::insert($context, 'bank_accounts', $accounts) + 1 + count($lines);
    }
}
