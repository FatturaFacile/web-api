<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Console;

use Illuminate\Console\Command;
use Modules\FiduciaryPortal\Models\FiduciaryAuditLog;
use Modules\FiduciaryPortal\Services\FiduciaryAuditChainVerifier;

/**
 * Verifies the SHA-256 hash chain of the fiduciary audit log of one or every tenant.
 */
final class VerifyFiduciaryAuditChainCommand extends Command
{
    protected $signature = 'fatturafacile:fiduciary-portal:verify-audit-chain {--tenant= : Only this tenant id}';

    protected $description = 'Verify the append-only hash chain of the fiduciary audit log';

    public function handle(FiduciaryAuditChainVerifier $verifier): int
    {
        $tenantIds = $this->option('tenant') ? [(string) $this->option('tenant')]
            : FiduciaryAuditLog::withoutGlobalScopes()->withTrashed()->whereNotNull('tenant_id')->distinct()->pluck('tenant_id')->all();
        $failed = 0;

        foreach ($tenantIds as $tenantId) {
            $result = $verifier->verify((string) $tenantId);
            $failed += $result['ok'] ? 0 : 1;
            $this->line("{$tenantId}: ".($result['ok'] ? "ok ({$result['checked']} entries)" : "BROKEN at sequence {$result['broken_at']} ({$result['reason']})"));
        }

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
