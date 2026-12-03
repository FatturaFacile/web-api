<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\BillsPortfolio\Domain\Enums\PortfolioAccountRole;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Models\AccountDefault;

/**
 * The ledger accounts of the portfolio posting roles: the seeded global defaults and the company overrides.
 */
final class AccountDefaultService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * Every role with the account it posts to (company row, else global default, else built-in default).
     *
     * @return list<array<string, mixed>>
     */
    public function all(): array
    {
        $rows = AccountDefault::query()->get()->groupBy('role');
        $result = [];

        foreach (PortfolioAccountRole::cases() as $role) {
            $candidates = $rows->get($role->value, collect());
            $own = $candidates->first(static fn (AccountDefault $row): bool => $row->tenant_id !== null);
            $global = $candidates->first(static fn (AccountDefault $row): bool => $row->tenant_id === null);
            $effective = $own ?? $global;
            $defaults = $role->defaults();

            $result[] = [
                'role' => $role->value,
                'account_code' => $effective !== null ? $effective->account_code : $defaults['code'],
                'account_name' => $effective !== null ? $effective->account_name : $defaults['name'],
                'account_type' => $effective !== null ? $effective->account_type : $defaults['type'],
                'normal_balance' => $effective !== null ? $effective->normal_balance : $defaults['balance'],
                'is_active' => $effective?->is_active ?? true,
                'is_custom' => $own !== null,
            ];
        }

        return $result;
    }

    /**
     * Points a role to another account of the company.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    public function save(string $role, array $data, ?string $userId): array
    {
        if (PortfolioAccountRole::tryFrom($role) === null) {
            throw PortfolioException::because('unknown_account_role', ['role' => $role], 404);
        }

        $tenantId = (string) $this->tenantContext->getTenantId();
        $row = AccountDefault::query()->where('tenant_id', $tenantId)->where('role', $role)->first();
        $payload = [
            'account_code' => (string) $data['account_code'],
            'account_name' => (string) $data['account_name'],
            'account_type' => (string) $data['account_type'],
            'normal_balance' => (string) $data['normal_balance'],
            'is_active' => (bool) ($data['is_active'] ?? true),
        ];

        if ($row === null) {
            AccountDefault::query()->create($payload + ['tenant_id' => $tenantId, 'company_id' => $tenantId, 'role' => $role, 'created_by' => $userId]);
        } else {
            $row->fill($payload + ['updated_by' => $userId])->save();
        }

        return collect($this->all())->firstWhere('role', $role) ?? [];
    }
}
