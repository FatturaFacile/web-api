<?php

declare(strict_types=1);

namespace Modules\Inventory\Support;

use App\Models\Tenant;
use Modules\Inventory\Models\InventoryCountPolicy;

/**
 * The ledger accounts of the monthly inventory closing journal: the inventory asset account and the account of the
 * variation (gain / loss against the valuation). A tenant that configured its counting policy
 * (InventoryCountPolicy) keeps those accounts, the same ones the physical count differences use. Without a stored
 * policy the accounts follow the accounting standard of the tenant's country: Swiss KMU (1200 Handelswaren / 4900
 * Bestandesaenderungen), Italian OIC (20.01 Merci / 50.04 Variazione delle rimanenze), otherwise the module defaults.
 */
final class InventoryClosingAccounts
{
    public const string KMU = 'kmu';

    public const string OIC = 'oic';

    public const string GENERIC = 'generic';

    /**
     * @return array{standard: string, inventory: array{code: string, name: string, type: string, balance: string}, gain: array{code: string, name: string, type: string, balance: string}, loss: array{code: string, name: string, type: string, balance: string}}
     */
    public static function forTenant(string $tenantId): array
    {
        $standard = self::standardOf($tenantId);
        $stored = InventoryCountPolicy::withoutGlobalScopes()->where('tenant_id', $tenantId)->first();

        $inventory = ['code' => '1200', 'name' => 'Merchandise Inventory Asset', 'type' => 'asset', 'balance' => 'debit'];
        $gain = ['code' => '4910', 'name' => 'Inventory Gain (Sopravvenienze Attive)', 'type' => 'revenue', 'balance' => 'credit'];
        $loss = ['code' => '5100', 'name' => 'Inventory Variance & Shrinkage', 'type' => 'expense', 'balance' => 'debit'];

        if ($standard === self::KMU) {
            $inventory = ['code' => '1200', 'name' => 'Handelswaren', 'type' => 'asset', 'balance' => 'debit'];
            $gain = $loss = ['code' => '4900', 'name' => 'Bestandesaenderungen', 'type' => 'expense', 'balance' => 'debit'];
        } elseif ($standard === self::OIC) {
            $inventory = ['code' => '20.01', 'name' => 'Merci', 'type' => 'asset', 'balance' => 'debit'];
            $gain = $loss = ['code' => '50.04', 'name' => 'Variazione delle rimanenze', 'type' => 'expense', 'balance' => 'debit'];
        }

        if ($stored !== null) {
            $inventory['code'] = (string) $stored->inventory_account_code;
            $gain['code'] = (string) $stored->gain_account_code;
            $loss['code'] = (string) $stored->loss_account_code;
        }

        return ['standard' => $standard, 'inventory' => $inventory, 'gain' => $gain, 'loss' => $loss];
    }

    public static function standardOf(string $tenantId): string
    {
        return match (strtoupper((string) Tenant::withoutGlobalScopes()->whereKey($tenantId)->value('country'))) {
            'CH', 'LI' => self::KMU,
            'IT' => self::OIC,
            default => self::GENERIC,
        };
    }
}
