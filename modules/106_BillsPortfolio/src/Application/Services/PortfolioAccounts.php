<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use Illuminate\Support\Str;
use Modules\BillsPortfolio\Domain\Enums\PortfolioAccountRole;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Models\AccountDefault;
use Modules\GeneralLedger\Enums\PostingAccountRole;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Services\PostingAccountResolver;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Treasury\Models\BankAccount;

/**
 * The ledger accounts of the portfolio postings. A role resolves to the account the company chose in the account defaults (else the seeded global
 * default, else the built-in default of the role); the account is created in the chart of accounts on first use, like the other posting listeners do.
 * Receivables and payables use the default posting accounts of the General Ledger; a bank account uses its own ledger account, else 1100.
 *
 * Plan lines name their account by a key: `receivable`, `payable`, `bank` or `r:<role>`.
 */
final class PortfolioAccounts
{
    /**
     * The account of a plan line key, created in the chart of accounts when it does not exist yet.
     */
    public function resolve(string $tenantId, string $key, ?string $bankAccountId): ChartOfAccount
    {
        $spec = $this->spec($tenantId, $key, $bankAccountId);

        if ($spec['account'] !== null) {
            return $spec['account'];
        }

        return $this->ensure($tenantId, $spec['code'], $spec['name'], $spec['type'], $spec['balance']);
    }

    /**
     * Code and name of the account of a plan line key, without creating anything.
     *
     * @return array{code: string, name: string}
     */
    public function describe(string $tenantId, string $key, ?string $bankAccountId): array
    {
        $spec = $this->spec($tenantId, $key, $bankAccountId);

        return ['code' => $spec['account'] !== null ? (string) $spec['account']->account_code : $spec['code'], 'name' => $spec['account'] !== null ? (string) $spec['account']->name : $spec['name']];
    }

    /**
     * @return array{account: ?ChartOfAccount, code: string, name: string, type: string, balance: string}
     */
    private function spec(string $tenantId, string $key, ?string $bankAccountId): array
    {
        if (str_starts_with($key, 'r:')) {
            $role = PortfolioAccountRole::tryFrom(substr($key, 2)) ?? throw PortfolioException::because('unknown_account_role', ['role' => $key], 500);

            return $this->roleSpec($tenantId, $role);
        }

        return match ($key) {
            'receivable' => $this->controlSpec(app(PostingAccountResolver::class)->account($tenantId, PostingAccountRole::Receivables), '1200', 'Crediti vs clienti', 'asset', 'debit'),
            'payable' => $this->controlSpec(app(PostingAccountResolver::class)->account($tenantId, PostingAccountRole::Payables), '2100', 'Debiti vs fornitori', 'liability', 'credit'),
            'bank' => $this->bankSpec($tenantId, $bankAccountId),
            default => throw PortfolioException::because('unknown_account_role', ['role' => $key], 500),
        };
    }

    /**
     * @return array{account: ?ChartOfAccount, code: string, name: string, type: string, balance: string}
     */
    private function roleSpec(string $tenantId, PortfolioAccountRole $role): array
    {
        $row = AccountDefault::withoutGlobalScopes()
            ->where('role', $role->value)
            ->where('is_active', true)
            ->where(static fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))
            ->get()
            ->sortBy(static fn (AccountDefault $default): int => $default->tenant_id === null ? 1 : 0)
            ->first();
        $defaults = $role->defaults();

        return [
            'account' => null,
            'code' => $row !== null ? $row->account_code : $defaults['code'],
            'name' => $row !== null ? $row->account_name : $defaults['name'],
            'type' => $row !== null ? $row->account_type : $defaults['type'],
            'balance' => $row !== null ? $row->normal_balance : $defaults['balance'],
        ];
    }

    /**
     * @return array{account: ?ChartOfAccount, code: string, name: string, type: string, balance: string}
     */
    private function controlSpec(?ChartOfAccount $account, string $code, string $name, string $type, string $balance): array
    {
        return ['account' => $account, 'code' => $code, 'name' => $name, 'type' => $type, 'balance' => $balance];
    }

    /**
     * @return array{account: ?ChartOfAccount, code: string, name: string, type: string, balance: string}
     */
    private function bankSpec(string $tenantId, ?string $bankAccountId): array
    {
        $bank = $bankAccountId === null ? null : BankAccount::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($bankAccountId);
        $account = $bank?->gl_account_id === null ? null : ChartOfAccount::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($bank->gl_account_id);

        return $this->controlSpec($account, '1100', 'Banca c/c', 'asset', 'debit');
    }

    private function ensure(string $tenantId, string $code, string $name, string $type, string $normalBalance): ChartOfAccount
    {
        return ChartOfAccount::withoutGlobalScopes()->firstOrCreate(
            ['tenant_id' => $tenantId, 'account_code' => $code],
            [
                'id' => (string) Str::uuid7(),
                'code' => $code,
                'name' => $name,
                'type' => $type,
                'account_class' => $type,
                'account_type' => $type,
                'normal_balance' => $normalBalance,
                'currency' => TenantAccountingCurrency::of($tenantId),
                'is_active' => true,
            ]
        );
    }
}
