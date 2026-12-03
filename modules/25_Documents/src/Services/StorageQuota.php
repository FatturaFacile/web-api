<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use App\Services\Tenancy\TenantContext;
use Modules\Documents\Exceptions\StorageQuotaExceededException;
use Modules\Documents\Models\DmsBlob;
use Modules\Documents\Models\DmsDocumentVersion;
use Modules\Documents\Models\DmsTenantQuota;

/**
 * Storage accounting of the vault. The quota is measured on the physical, deduplicated bytes of the tenant, so a file
 * stored twice costs once; the logical total (sum of every version) shows what deduplication saves.
 */
final readonly class StorageQuota
{
    /**
     * Inject the collaborators.
     */
    public function __construct(private TenantContext $tenantContext) {}

    /**
     * Quota of the active tenant in bytes, or null when unlimited.
     */
    public function quotaBytes(): ?int
    {
        $row = DmsTenantQuota::query()->where('tenant_id', $this->tenantId())->first();

        if ($row !== null) {
            return $row->quota_bytes;
        }

        $default = config('dms.quota.default_bytes');

        return $default === null ? null : (int) $default;
    }

    /**
     * Sets the quota of the active tenant (null: unlimited).
     */
    public function setQuota(?int $bytes): DmsTenantQuota
    {
        return DmsTenantQuota::query()->updateOrCreate(['tenant_id' => $this->tenantId()], ['quota_bytes' => $bytes]);
    }

    /**
     * @return array{quota_bytes: ?int, physical_bytes: int, logical_bytes: int, saved_bytes: int, available_bytes: ?int, used_ratio: ?float, is_near_limit: bool, is_full: bool, blob_count: int, version_count: int}
     */
    public function usage(): array
    {
        $physical = (int) DmsBlob::query()->where('tenant_id', $this->tenantId())->sum('stored_size');
        $logical = (int) DmsDocumentVersion::query()->where('tenant_id', $this->tenantId())->whereNull('attachment_id')->sum('size');
        $quota = $this->quotaBytes();
        $ratio = $quota === null || $quota === 0 ? null : round($physical / $quota, 4);

        return [
            'quota_bytes' => $quota,
            'physical_bytes' => $physical,
            'logical_bytes' => $logical,
            'saved_bytes' => max(0, $logical - $physical),
            'available_bytes' => $quota === null ? null : max(0, $quota - $physical),
            'used_ratio' => $ratio,
            'is_near_limit' => $ratio !== null && $ratio >= (float) config('dms.quota.warning_ratio', 0.9),
            'is_full' => $quota !== null && $physical >= $quota,
            'blob_count' => DmsBlob::query()->where('tenant_id', $this->tenantId())->count(),
            'version_count' => DmsDocumentVersion::query()->where('tenant_id', $this->tenantId())->count(),
        ];
    }

    /**
     * @throws StorageQuotaExceededException when storing `$additionalBytes` more would pass the quota
     */
    public function assertRoomFor(int $additionalBytes): void
    {
        $quota = $this->quotaBytes();

        if ($quota === null) {
            return;
        }

        $used = (int) DmsBlob::query()->where('tenant_id', $this->tenantId())->sum('stored_size');

        if ($used + $additionalBytes > $quota) {
            throw new StorageQuotaExceededException($quota, $used, $additionalBytes);
        }
    }

    private function tenantId(): string
    {
        return (string) $this->tenantContext->getTenantId();
    }
}
