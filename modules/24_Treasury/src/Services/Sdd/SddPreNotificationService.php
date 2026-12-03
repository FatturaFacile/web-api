<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use App\Models\Contact;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Mail;
use Illuminate\Validation\ValidationException;
use Modules\Invoicing\Models\ReceivableItem;
use Modules\Treasury\Models\SddCollectionItem;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Models\SddPreNotification;
use Throwable;

/**
 * The advance notice of a direct debit. The debtor is told the amount, the collection date and the mandate reference at
 * least `notice_days` before the collection date (14 calendar days under the EPC rulebook unless the mandate agrees
 * another period). A collection batch cannot include a debit without a valid notice, unless the batch is explicitly
 * released from the check.
 */
final class SddPreNotificationService
{
    /**
     * Open receivables of customers with an active mandate of the scheme that fall due by the collection date and are not
     * already in a collection batch, with the notice they hold (if any).
     *
     * @return list<array{receivable: ReceivableItem, mandate: SddMandate, amount: string, notification: SddPreNotification|null, notice_valid: bool}>
     */
    public function candidates(CarbonImmutable $collectionDate, string $scheme, ?string $customerId = null): array
    {
        $busy = SddCollectionItem::query()
            ->where('status', SddCollectionItem::PENDING)
            ->whereHas('batch', static fn ($batch) => $batch->where('status', '!=', 'cancelled'))
            ->pluck('receivable_item_id')
            ->all();

        $mandates = SddMandate::query()
            ->where('scheme', $scheme)
            ->where('status', SddMandate::ACTIVE)
            ->when($customerId, fn ($query, string $value) => $query->where('customer_id', $value))
            ->get()
            ->filter(fn (SddMandate $mandate): bool => $mandate->isCollectable($collectionDate))
            ->keyBy('customer_id');

        if ($mandates->isEmpty()) {
            return [];
        }

        $items = ReceivableItem::query()
            ->whereIn('customer_id', $mandates->keys()->all())
            ->whereIn('status', [ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusOverdue])
            ->where('open_amount', '>', 0)
            ->where('currency', 'EUR')
            ->whereDate('due_date', '<=', $collectionDate->toDateString())
            ->whereNotIn('id', $busy)
            ->orderBy('due_date')
            ->get();

        $rows = [];

        foreach ($items as $item) {
            $mandate = $mandates->get($item->customer_id);

            if ($mandate === null) {
                continue;
            }

            $notice = $this->validNotice($mandate, $item, $collectionDate);
            $rows[] = [
                'receivable' => $item,
                'mandate' => $mandate,
                'amount' => bcadd((string) $item->open_amount, '0', 2),
                'notification' => $notice ?? $this->latest($item),
                'notice_valid' => $notice !== null,
            ];
        }

        return $rows;
    }

    /**
     * The notice that covers this very debit: same mandate, amount and collection date, sent at least `notice_days`
     * calendar days before it.
     */
    public function validNotice(SddMandate $mandate, ReceivableItem $item, CarbonImmutable $collectionDate): ?SddPreNotification
    {
        return SddPreNotification::query()
            ->where('mandate_id', $mandate->id)
            ->where('receivable_item_id', $item->id)
            ->where('status', SddPreNotification::SENT)
            ->whereDate('collection_date', $collectionDate->toDateString())
            ->where('amount', bcadd((string) $item->open_amount, '0', 2))
            ->get()
            ->first(fn (SddPreNotification $notice): bool => $notice->notified_at->startOfDay()->addDays($mandate->notice_days)->lessThanOrEqualTo($collectionDate->startOfDay()));
    }

    /**
     * Records and sends the advance notice of one debit.
     *
     * @throws ValidationException when the notice would be too late for the notice period of the mandate
     */
    public function notify(SddMandate $mandate, ReceivableItem $item, CarbonImmutable $collectionDate, string $channel, ?string $userId, ?CarbonImmutable $now = null): SddPreNotification
    {
        $now ??= CarbonImmutable::now();

        if ($now->startOfDay()->addDays($mandate->notice_days)->greaterThan($collectionDate->startOfDay())) {
            throw ValidationException::withMessages(['collection_date' => __('treasury_sdd.errors.notice_too_late', ['days' => $mandate->notice_days])]);
        }

        $amount = bcadd((string) $item->open_amount, '0', 2);
        $contact = Contact::query()->find($item->customer_id);
        $recipient = $channel === SddPreNotification::CHANNEL_EMAIL ? (string) $contact?->email : null;
        $params = [
            'amount' => $amount.' '.$item->currency,
            'date' => $collectionDate->format('d/m/Y'),
            'reference' => $mandate->mandate_reference,
            'document' => (string) $item->document_number,
        ];
        $body = __('treasury_sdd.prenotification.body', $params);
        $status = SddPreNotification::SENT;
        $error = null;

        if ($channel === SddPreNotification::CHANNEL_EMAIL) {
            if ($recipient === null || $recipient === '') {
                $status = SddPreNotification::FAILED;
                $error = __('treasury_sdd.errors.no_email');
            } else {
                try {
                    Mail::raw($body, static function ($message) use ($recipient, $params): void {
                        $message->to($recipient)->subject(__('treasury_sdd.prenotification.subject', $params));
                    });
                } catch (Throwable $exception) {
                    $status = SddPreNotification::FAILED;
                    $error = mb_substr($exception->getMessage(), 0, 255);
                }
            }
        }

        return SddPreNotification::create([
            'tenant_id' => $mandate->tenant_id,
            'mandate_id' => $mandate->id,
            'receivable_item_id' => $item->id,
            'mandate_reference' => $mandate->mandate_reference,
            'amount' => $amount,
            'currency' => $item->currency,
            'collection_date' => $collectionDate->toDateString(),
            'channel' => $channel,
            'recipient' => $recipient,
            'status' => $status,
            'notice_days' => $mandate->notice_days,
            'body' => $body,
            'error' => $error,
            'notified_at' => $now,
            'created_by' => $userId,
        ]);
    }

    /**
     * Notifies the debtor of a receivable under the active mandate of its customer.
     *
     * @throws ValidationException when the customer has no active mandate or the notice would be too late
     */
    public function notifyReceivable(string $receivableId, CarbonImmutable $collectionDate, string $channel, ?string $userId): SddPreNotification
    {
        $item = ReceivableItem::query()->findOrFail($receivableId);
        $mandate = SddMandate::query()->where('customer_id', $item->customer_id)->where('status', SddMandate::ACTIVE)->first();

        if ($mandate === null) {
            throw ValidationException::withMessages(['receivable_item_id' => __('treasury_sdd.errors.no_active_mandate')]);
        }

        return $this->notify($mandate, $item, $collectionDate, $channel, $userId);
    }

    /**
     * Sends the notices that are still missing for the collection date.
     *
     * @return array{sent: int, failed: int, too_late: int}
     */
    public function notifyAll(CarbonImmutable $collectionDate, string $scheme, string $channel, ?string $userId): array
    {
        $result = ['sent' => 0, 'failed' => 0, 'too_late' => 0];

        foreach ($this->candidates($collectionDate, $scheme) as $row) {
            if ($row['notice_valid']) {
                continue;
            }

            try {
                $notice = $this->notify($row['mandate'], $row['receivable'], $collectionDate, $channel, $userId);
            } catch (ValidationException) {
                $result['too_late']++;

                continue;
            }

            $result[$notice->status === SddPreNotification::SENT ? 'sent' : 'failed']++;
        }

        return $result;
    }

    /**
     * @return Collection<int, SddPreNotification>
     */
    public function history(?string $mandateId = null): Collection
    {
        return SddPreNotification::query()
            ->when($mandateId, fn ($query, string $value) => $query->where('mandate_id', $value))
            ->latest('notified_at')
            ->limit(500)
            ->get();
    }

    private function latest(ReceivableItem $item): ?SddPreNotification
    {
        return SddPreNotification::query()->where('receivable_item_id', $item->id)->latest('notified_at')->first();
    }
}
