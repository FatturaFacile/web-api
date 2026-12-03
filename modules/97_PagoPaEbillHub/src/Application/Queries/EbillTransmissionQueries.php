<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\PagoPaEbillHub\Domain\Enums\HubTransmissionStatus;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Models\EbillTransmission;

/**
 * Reads of the transmission monitor: the transmissions of the biller profiles, filtered by the lifecycle badge of the hub.
 */
final class EbillTransmissionQueries
{
    /**
     * @param  array<string, mixed>  $filters  biller_profile_id, status (hub badge), invoice_id, customer_id
     * @return LengthAwarePaginator<int, EbillTransmission>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = EbillTransmission::query()->with(['invoice', 'contact'])->whereNotNull('biller_profile_id')->orderByDesc('created_at');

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

        $page = $query->paginate($perPage);
        $this->attachBillerProfiles($page->items());

        return $page;
    }

    public function find(string $id): EbillTransmission
    {
        $transmission = EbillTransmission::query()->with(['invoice', 'contact', 'events'])->whereNotNull('biller_profile_id')->findOrFail($id);
        $this->attachBillerProfiles([$transmission]);

        return $transmission;
    }

    public function latestForInvoice(string $invoiceId): ?EbillTransmission
    {
        $transmission = EbillTransmission::query()->with(['invoice', 'contact', 'events'])->whereNotNull('biller_profile_id')->where('invoice_id', $invoiceId)->latest('created_at')->first();
        if ($transmission !== null) {
            $this->attachBillerProfiles([$transmission]);
        }

        return $transmission;
    }

    /**
     * The hub registers the billerProfile relation at runtime on the SwissEbill model, so the profiles are read in one query
     * and set on the transmissions instead of being eager loaded by name.
     *
     * @param  iterable<EbillTransmission>  $transmissions
     */
    private function attachBillerProfiles(iterable $transmissions): void
    {
        $ids = [];

        foreach ($transmissions as $transmission) {
            $ids[] = $transmission->biller_profile_id;
        }

        $profiles = EbillBillerProfile::query()->whereIn('id', array_values(array_unique(array_filter($ids))))->get()->keyBy('id');

        foreach ($transmissions as $transmission) {
            $transmission->setRelation('billerProfile', $profiles->get($transmission->biller_profile_id));
        }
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
