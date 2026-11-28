<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\PatientDossier;

/**
 * Queues the billable expenses of a horse (boarding, visits, medications, farrier, reproduction) until the syndicate split billing invoices them.
 * An expense created for a source record is recorded once.
 */
final class ExpenseRecorder
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    public function defaultVatRate(string $jurisdiction): float
    {
        return (float) config('equine_vertical.vat.'.$jurisdiction, 0);
    }

    public function record(
        PatientDossier $dossier,
        ExpenseSource $source,
        string $description,
        string $date,
        float $net,
        ?float $vatRate = null,
        ?string $originType = null,
        ?string $originId = null,
    ): ?BillableExpense {
        if ($net <= 0) {
            return null;
        }

        if ($originType !== null && $originId !== null) {
            $existing = BillableExpense::query()->where('origin_type', $originType)->where('origin_id', $originId)->first();

            if ($existing !== null) {
                return $existing;
            }
        }

        return BillableExpense::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'dossier_id' => (string) $dossier->id,
            'source' => $source->value,
            'description' => mb_substr($description, 0, 255),
            'expense_date' => $date,
            'amount_net' => round($net, 2),
            'vat_rate' => $vatRate ?? $this->defaultVatRate($dossier->jurisdiction),
            'origin_type' => $originType,
            'origin_id' => $originId,
        ]);
    }
}
