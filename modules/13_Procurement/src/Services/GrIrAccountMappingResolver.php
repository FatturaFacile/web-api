<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use App\Models\Tenant;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Procurement\DTOs\GrIrAccountSet;
use Modules\Procurement\Models\GrIrAccountMapping;

/**
 * The accounts of the GR/IR closing of a company. The accounting standard follows the country of the company (Swiss OR /
 * Swiss GAAP FER, Italian OIC). The mapping of the company wins, then the default row of the standard, then
 * config/procurement_grir.php; an account missing from the chart of the company is created on first use, as the other
 * posting resolvers do.
 */
final class GrIrAccountMappingResolver
{
    public function standardFor(string $tenantId): string
    {
        $country = strtoupper((string) Tenant::query()->whereKey($tenantId)->value('country'));
        $standard = config("procurement_grir.country_standards.{$country}");

        return is_string($standard) && $standard !== '' ? $standard : (string) config('procurement_grir.fallback_standard', 'oic');
    }

    public function resolve(string $tenantId): GrIrAccountSet
    {
        $standard = $this->standardFor($tenantId);

        $mappings = GrIrAccountMapping::withoutGlobalScopes()
            ->where('accounting_standard', $standard)
            ->where('is_active', true)
            ->where(static fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))
            ->get();

        $own = $mappings->firstWhere('tenant_id', $tenantId);
        $default = $mappings->first(static fn (GrIrAccountMapping $mapping): bool => $mapping->tenant_id === null);
        $row = $own ?? $default;

        if ($row !== null) {
            return new GrIrAccountSet(
                accountingStandard: $standard,
                clearingAccountCode: (string) $row->clearing_account_code,
                clearingAccountName: (string) $row->clearing_account_name,
                accruedAccountCode: (string) $row->accrued_account_code,
                accruedAccountName: (string) $row->accrued_account_name,
                source: $own !== null ? GrIrAccountSet::SourceTenant : GrIrAccountSet::SourceDefault,
            );
        }

        /** @var array<string, string> $config */
        $config = (array) config("procurement_grir.standards.{$standard}", config('procurement_grir.standards.'.config('procurement_grir.fallback_standard', 'oic')));

        return new GrIrAccountSet(
            accountingStandard: $standard,
            clearingAccountCode: (string) $config['clearing_account_code'],
            clearingAccountName: (string) $config['clearing_account_name'],
            accruedAccountCode: (string) $config['accrued_account_code'],
            accruedAccountName: (string) $config['accrued_account_name'],
            source: GrIrAccountSet::SourceConfig,
        );
    }

    /**
     * The liability account of the company chart for a code of the mapping, created when the chart lacks it.
     */
    public function liabilityAccount(string $tenantId, string $code, string $name): ChartOfAccount
    {
        return ChartOfAccount::withoutGlobalScopes()->firstOrCreate(
            ['tenant_id' => $tenantId, 'account_code' => $code],
            [
                'id' => (string) Str::uuid7(),
                'name' => $name,
                'account_class' => 'liability',
                'account_type' => 'liability',
                'normal_balance' => 'credit',
                'currency' => TenantAccountingCurrency::of($tenantId),
                'is_active' => true,
            ]
        );
    }
}
