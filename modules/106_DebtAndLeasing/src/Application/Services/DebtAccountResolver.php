<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use Illuminate\Support\Str;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Treasury\Models\BankAccount;

/**
 * The ledger accounts of the debt and leasing postings. An account named on the contract wins; otherwise the default
 * code of config/debt_and_leasing.php is used, created in the chart of accounts of the tenant on first use.
 */
final class DebtAccountResolver
{
    /**
     * @param  'loan_debt'|'interest_expense'|'fees_expense'|'lease_liability'|'lease_interest_expense'|'lease_cost'|'prepaid_maxicanone'|'asset_acquisition'|'bank'|'guarantee_commission'  $role
     */
    public function account(string $tenantId, string $role, ?string $overrideAccountId = null): ChartOfAccount
    {
        if ($overrideAccountId !== null) {
            $account = ChartOfAccount::withoutGlobalScopes()->where('tenant_id', $tenantId)->whereKey($overrideAccountId)->first();
            if ($account !== null) {
                return $account;
            }
        }

        /** @var array{code: string, name: string, type: string, normal_balance: string} $default */
        $default = config("debt_and_leasing.accounts.{$role}");

        return ChartOfAccount::withoutGlobalScopes()->firstOrCreate(
            ['tenant_id' => $tenantId, 'account_code' => $default['code']],
            [
                'id' => (string) Str::uuid7(),
                'name' => $default['name'],
                'account_class' => $default['type'],
                'account_type' => $default['type'],
                'normal_balance' => $default['normal_balance'],
                'currency' => TenantAccountingCurrency::of($tenantId),
                'is_active' => true,
            ]
        );
    }

    /**
     * The ledger account of the paying bank account, else the default bank account.
     */
    public function bank(string $tenantId, ?string $bankAccountId): ChartOfAccount
    {
        if ($bankAccountId !== null) {
            $glAccountId = BankAccount::withoutGlobalScopes()->where('tenant_id', $tenantId)->whereKey($bankAccountId)->value('gl_account_id');

            return $this->account($tenantId, 'bank', $glAccountId === null ? null : (string) $glAccountId);
        }

        return $this->account($tenantId, 'bank');
    }
}
