<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\PagoPaEbillHub\Domain\Enums\HubTransmissionStatus;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Models\EbillTransmission;

/**
 * Reads of the transmission monitor: the transmissions of the biller profiles, filtered by the lifecycle badge of the hub.
 */
final class EbillTransmissionQueries
{
    private const array WITH = ['invoice', 'contact', 'billerProfile'];

    /**
     * @param  array<string, mixed>  $filters  biller_profile_id, status (hub badge), invoice_id, customer_id
     * @return LengthAwarePaginator<int, EbillTransmission>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = EbillTransmission::query()->with(self::WITH)->whereNotNull('biller_profile_id')->orderByDesc('created_at');

        foreach (['biller_profile_id', 'invoice_id'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['customer_id'])) {
            $query->where('contact_id', (string) $filters['customer_id']);
        }

        $status = HubTransmissionStatus::tryFrom((string) ($filters['status'] ?? ''));

        if ($status !== null) {
            $this->byBadge($query, $status);
        }

        return $query->paginate($perPage);
    }

    public function find(string $id): EbillTransmission
    {
        return EbillTransmission::query()->with([...self::WITH, 'events'])->whereNotNull('biller_profile_id')->findOrFail($id);
    }

    public function latestForInvoice(string $invoiceId): ?EbillTransmission
    {
        return EbillTransmission::query()->with([...self::WITH, 'events'])->whereNotNull('biller_profile_id')->where('invoice_id', $invoiceId)->latest('created_at')->first();
    }

    /**
     * @param  Builder<EbillTransmission>  $query
     */
    private function byBadge(Builder $query, HubTransmissionStatus $badge): void
    {
        if ($badge === HubTransmissionStatus::FallbackTriggered) {
            $query->whereNotNull('fallback_executed_at');

            return;
        }

        $query->whereNull('fallback_executed_at')->where(static function (Builder $inner) use ($badge): void {
            match ($badge) {
                HubTransmissionStatus::Queued => $inner->whereIn('status', [EbillTransmissionStatus::Draft->value, EbillTransmissionStatus::Queued->value]),
                HubTransmissionStatus::Submitted => $inner->where('status', EbillTransmissionStatus::Transmitted->value),
                HubTransmissionStatus::DeliveredToEbanking => $inner->where('status', EbillTransmissionStatus::DeliveredToEbanking->value)->whereNull('viewed_at'),
                HubTransmissionStatus::Viewed => $inner->where('status', EbillTransmissionStatus::DeliveredToEbanking->value)->whereNotNull('viewed_at'),
                HubTransmissionStatus::ApprovedForPayment => $inner->where('status', EbillTransmissionStatus::ApprovedByDebtor->value),
                HubTransmissionStatus::Paid => $inner->where('status', EbillTransmissionStatus::PaidReconciled->value),
                HubTransmissionStatus::Rejected => $inner->whereIn('status', [EbillTransmissionStatus::RejectedByDebtor->value, EbillTransmissionStatus::FailedTechnical->value, EbillTransmissionStatus::Cancelled->value]),
            };
        });
    }
}
