<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use App\Support\Database\TransactionLock;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Picking\Support\Gs1;

/**
 * Allocates the identifiers of a load unit: the GS1 SSCC-18 (extension digit 3, which keeps the serial space apart from the
 * parcels of the packing workbench, that use extension digit 0) and the internal LPN.
 */
final class SsccAllocator
{
    public const int EXTENSION_DIGIT = 3;

    /**
     * Next SSCC of the tenant. Call inside the transaction that stores the unit: the lock is held until it ends.
     */
    public function nextSscc(string $tenantId): string
    {
        TransactionLock::acquire("wms:load-unit-sscc:{$tenantId}");
        $serial = WmsLoadUnit::withTrashed()->where('tenant_id', $tenantId)->whereNotNull('sscc')->count() + 1;

        return Gs1::sscc((string) config('wms_picking.sscc_company_prefix', '0000000'), $serial, self::EXTENSION_DIGIT);
    }

    /**
     * Next internal LPN of the tenant: LPN-000001.
     */
    public function nextLpn(string $tenantId): string
    {
        TransactionLock::acquire("wms:load-unit-lpn:{$tenantId}");
        $serial = WmsLoadUnit::withTrashed()->where('tenant_id', $tenantId)->count() + 1;

        return 'LPN-'.str_pad((string) $serial, 6, '0', STR_PAD_LEFT);
    }
}
