<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * The claim of a run on one source record. The unique (tenant, kind, source) index of its table is what makes double
 * billing impossible even when two runs are created at the same time. A claim is deleted for good when its run is
 * cancelled, which releases the source.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $run_id
 * @property string $source_kind
 * @property string $source_id
 */
final class SelfBillingSourceLink extends BaseEnterpriseModel
{
    protected $table = 'sp_self_billing_source_links';
}
