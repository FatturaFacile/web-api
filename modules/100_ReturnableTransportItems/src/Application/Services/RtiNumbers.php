<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use App\Services\Tenancy\TenantContext;
use App\Support\Database\TransactionLock;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Document numbers of the module (movements, billings, pickup requests): PREFIX-YEAR-000001, sequential per company and year. The number is allocated under a
 * named lock inside the surrounding transaction, so two concurrent postings never get the same one. Soft deleted rows still count.
 */
final class RtiNumbers
{
    public const string MOVEMENT = 'RTI-MOV';

    public const string BILLING = 'RTI-DEM';

    public const string PICKUP = 'RTI-PUR';

    public const string DEPOSIT = 'RTI-DEP';

    public function __construct(private readonly TenantContext $tenants) {}

    /**
     * @param  class-string<BaseEnterpriseModel>  $model
     */
    public function next(string $prefix, string $model, string $column): string
    {
        $year = now()->format('Y');
        TransactionLock::acquire('rti-number:'.(string) $this->tenants->getTenantId().':'.$prefix.':'.$year);

        $count = $model::withTrashed()->where($column, 'like', $prefix.'-'.$year.'-%')->count();
        $number = sprintf('%s-%s-%06d', $prefix, $year, $count + 1);

        // A gap (a row removed by hand) must never produce a duplicate: move on until the number is free.
        while ($model::withTrashed()->where($column, $number)->exists()) {
            $count++;
            $number = sprintf('%s-%s-%06d', $prefix, $year, $count + 1);
        }

        return $number;
    }
}
