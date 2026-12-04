<?php

declare(strict_types=1);

namespace Modules\Procurement\DTOs;

/**
 * The accounts of a GR/IR closing, resolved for a company: the accounting standard it follows, the clearing account
 * debited and the accrued liability account credited, and where the mapping came from (tenant, default or config).
 */
final readonly class GrIrAccountSet
{
    public const string SourceTenant = 'tenant';

    public const string SourceDefault = 'default';

    public const string SourceConfig = 'config';

    public function __construct(
        public string $accountingStandard,
        public string $clearingAccountCode,
        public string $clearingAccountName,
        public string $accruedAccountCode,
        public string $accruedAccountName,
        public string $source,
    ) {}

    /**
     * @return array<string, string>
     */
    public function toArray(): array
    {
        return [
            'accounting_standard' => $this->accountingStandard,
            'clearing_account_code' => $this->clearingAccountCode,
            'clearing_account_name' => $this->clearingAccountName,
            'accrued_account_code' => $this->accruedAccountCode,
            'accrued_account_name' => $this->accruedAccountName,
            'source' => $this->source,
        ];
    }
}
