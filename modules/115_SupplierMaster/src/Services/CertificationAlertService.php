<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Notification;
use Modules\Procurement\Models\SupplierDocument;
use Modules\SupplierMaster\Events\SupplierCertificationChanged;
use Modules\SupplierMaster\Models\CertificationAlert;
use Modules\SupplierMaster\Notifications\CertificationExpiryNotification;

/**
 * Daily certification expiry scheduler for the active company: alerts the purchasing and compliance members at the alert
 * days of the settings (default 30, 15 and the expiry day), once per certificate, threshold and expiry date, and asks for
 * the rating of the supplier whose certificate expired to be recalculated.
 */
final readonly class CertificationAlertService
{
    /** An expired certificate is still alerted (once) when the scheduler missed its expiry day, for this many days. */
    private const int CatchUpDays = 7;

    public function __construct(private RatingSettingsService $settings) {}

    /**
     * @return array{alerts: int, expired: int} alerts sent and certificates that expired since the previous run
     */
    public function run(?Carbon $today = null): array
    {
        $day = ($today ?? now())->copy()->startOfDay();
        $thresholds = $this->settings->current()->alertDays();
        sort($thresholds);
        $horizon = $day->copy()->addDays(max($thresholds))->toDateString();
        $sent = 0;
        $expired = 0;

        $documents = SupplierDocument::query()
            ->with('supplier')
            ->whereNotNull('expires_at')
            ->whereDate('expires_at', '<=', $horizon)
            ->whereDate('expires_at', '>=', $day->copy()->subDays(self::CatchUpDays)->toDateString())
            ->get();

        foreach ($documents as $document) {
            $supplier = $document->supplier;

            if ($supplier === null) {
                continue;
            }

            $daysLeft = (int) $day->diffInDays($document->expires_at->copy()->startOfDay(), false);
            $applicable = array_values(array_filter($thresholds, static fn (int $threshold): bool => $threshold >= $daysLeft));

            if ($applicable === []) {
                continue;
            }

            if ($daysLeft <= 0 && $daysLeft >= -1) {
                $expired++;
                Event::dispatch(new SupplierCertificationChanged((string) $supplier->id, (string) $supplier->tenant_id, 'certification_expired'));
            }

            $mostUrgent = min($applicable);
            $alreadySent = CertificationAlert::query()
                ->where('supplier_document_id', $document->id)
                ->where('threshold_days', $mostUrgent)
                ->whereDate('expires_at', $document->expires_at->toDateString())
                ->exists();

            if ($alreadySent) {
                continue;
            }

            $recipients = $this->recipients((string) $document->tenant_id);

            if ($recipients !== null && $recipients->isNotEmpty()) {
                Notification::send($recipients, new CertificationExpiryNotification((string) $supplier->id, (string) $supplier->company_name, (string) $document->document_type, $document->expires_at->toDateString(), $daysLeft));
            }

            foreach ($applicable as $threshold) {
                CertificationAlert::query()->firstOrCreate(
                    ['supplier_document_id' => $document->id, 'threshold_days' => $threshold, 'expires_at' => $document->expires_at->toDateString()],
                    ['sent_at' => now(), 'recipients_count' => $threshold === $mostUrgent ? (int) $recipients?->count() : 0],
                );
            }

            $sent++;
        }

        return ['alerts' => $sent, 'expired' => $expired];
    }

    /**
     * @return Collection<int, User>|null
     */
    private function recipients(string $tenantId): ?Collection
    {
        $tenant = Tenant::query()->find($tenantId);

        return $tenant?->users()->wherePivotIn('role', (array) config('supplier_master.alert_roles', []))->get();
    }
}
