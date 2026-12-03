<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * One entry of the history of an agreement or of a run: who did what, from which status to which.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $subject_type
 * @property string $subject_id
 * @property string $event
 * @property string|null $from_status
 * @property string|null $to_status
 * @property string|null $actor_id
 * @property string $actor_type
 * @property string|null $ip
 * @property array<string, mixed>|null $payload
 */
final class SelfBillingEvent extends BaseEnterpriseModel
{
    public const string AgreementSubject = 'AGREEMENT';

    public const string RunSubject = 'RUN';

    protected $table = 'sp_self_billing_events';

    protected function casts(): array
    {
        return ['payload' => 'array'];
    }
}
