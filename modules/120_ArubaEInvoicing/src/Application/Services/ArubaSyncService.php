<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaInvoiceStatus;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * Reconciliation with Aruba, used as the fallback of the callbacks: reads the sent and received invoices in windows of at most two days (the limit
 * of Aruba), keeps the ledger and the notifications up to date and imports the received invoices. The cursor moves after each completed window, so a
 * run that stops on a rate limit continues from where it stopped.
 */
final class ArubaSyncService
{
    private const int PageSize = 100;

    private const int MaxPendingNotificationLookups = 10;

    public function __construct(
        private readonly ArubaClient $client,
        private readonly ArubaTransmissionLedger $ledger,
        private readonly ArubaPassiveImporter $importer,
    ) {}

    /**
     * @return array{synced: int, notifications: int}
     */
    public function syncOut(ArubaConfiguration $configuration): array
    {
        $synced = 0;

        foreach ($this->windows($configuration->last_sync_out_at) as [$from, $to]) {
            foreach ($this->pages($configuration, 'out', $from, $to) as $item) {
                $this->ledger->upsertFromAruba(ArubaTransmission::Out, $item, 'sync');
                $synced++;
            }

            $configuration->forceFill(['last_sync_out_at' => $to])->save();
        }

        return ['synced' => $synced, 'notifications' => $this->syncPendingNotifications($configuration)];
    }

    /**
     * @return array{synced: int, imported: int, failed: int}
     */
    public function syncIn(ArubaConfiguration $configuration, Tenant $tenant): array
    {
        $totals = ['synced' => 0, 'imported' => 0, 'failed' => 0];

        foreach ($this->windows($configuration->last_sync_in_at) as [$from, $to]) {
            foreach ($this->pages($configuration, 'in', $from, $to) as $item) {
                $outcome = $this->receive($configuration, $tenant, $item);
                $totals['synced']++;
                $totals['imported'] += $outcome === ArubaPassiveImporter::Imported ? 1 : 0;
                $totals['failed'] += $outcome === ArubaPassiveImporter::Failed ? 1 : 0;
            }

            $configuration->forceFill(['last_sync_in_at' => $to])->save();
        }

        return $totals;
    }

    /**
     * Store a received invoice of the list or of a callback and import it.
     *
     * @param  array<string, mixed>  $item
     * @return string one of the outcomes of ArubaPassiveImporter (imported, duplicate, failed)
     */
    public function receive(ArubaConfiguration $configuration, Tenant $tenant, array $item): string
    {
        $transmission = $this->ledger->upsertFromAruba(ArubaTransmission::In, $item, 'sync');

        if ($transmission->imported_at !== null) {
            return ArubaPassiveImporter::Duplicate;
        }

        $content = isset($item['file']) ? base64_decode((string) $item['file'], true) : false;

        if ($content === false || $content === '') {
            $detail = $this->client->invoiceDetail($configuration, 'in', ['filename' => $transmission->filename]);
            $content = base64_decode((string) ($detail['file'] ?? ''), true);
            $transmission = $this->ledger->upsertFromAruba(ArubaTransmission::In, [...$detail, 'filename' => $transmission->filename], 'sync');
        }

        if ($content === false || $content === '') {
            return ArubaPassiveImporter::Failed;
        }

        return $this->importer->import($tenant, $transmission, $content);
    }

    /**
     * Ask Aruba for the notifications of one invoice and store them.
     */
    public function syncNotifications(ArubaConfiguration $configuration, ArubaTransmission $transmission): int
    {
        $direction = $transmission->direction === ArubaTransmission::In ? 'in' : 'out';
        $answer = $this->client->notifications($configuration, $direction, ['filename' => $transmission->filename]);
        $stored = 0;

        foreach ((array) ($answer['notifications'] ?? []) as $notification) {
            $notification = (array) $notification;

            if (empty($notification['filename'])) {
                continue;
            }

            $xml = isset($notification['file']) ? base64_decode((string) $notification['file'], true) : false;

            $this->ledger->recordNotification($direction, [
                'filename' => (string) $notification['filename'],
                'type' => isset($notification['docType']) ? (string) $notification['docType'] : null,
                'invoice_filename' => $transmission->filename,
                'aruba_id' => isset($notification['invoiceId']) ? (string) $notification['invoiceId'] : null,
                'result' => isset($notification['result']) ? (string) $notification['result'] : null,
                'notified_at' => isset($notification['notificationDate']) ? (string) $notification['notificationDate'] : null,
                'xml' => $xml === false ? null : $xml,
                'payload' => array_diff_key($notification, ['file' => true]),
            ]);
            $stored++;
        }

        return $stored;
    }

    /**
     * Polls the sent invoices that wait for an SDI answer (fallback of the callbacks). The search limit of Aruba (12 per minute) caps each run.
     */
    private function syncPendingNotifications(ArubaConfiguration $configuration): int
    {
        $pending = ArubaTransmission::query()
            ->where('direction', ArubaTransmission::Out)
            ->whereNotIn('status', array_map(static fn (ArubaInvoiceStatus $s): string => $s->value, array_filter(ArubaInvoiceStatus::cases(), static fn (ArubaInvoiceStatus $s): bool => $s->isFinal())))
            ->where('created_at', '>=', now()->subDays(30))
            ->orderBy('last_synced_at')
            ->limit(self::MaxPendingNotificationLookups)
            ->get();

        $stored = 0;

        foreach ($pending as $transmission) {
            $stored += $this->syncNotifications($configuration, $transmission);
            $transmission->forceFill(['last_synced_at' => now()])->save();
        }

        return $stored;
    }

    /**
     * @return iterable<array<string, mixed>>
     */
    private function pages(ArubaConfiguration $configuration, string $direction, CarbonImmutable $from, CarbonImmutable $to): iterable
    {
        $vat = $configuration->sender_vat_code;
        $filters = [
            'creationStartDate' => $from->toIso8601String(),
            'creationEndDate' => $to->toIso8601String(),
            'size' => self::PageSize,
            ...($vat !== null && $vat !== '' ? $direction === 'out'
                ? ['senderCountry' => $configuration->sender_country_code, 'senderVatcode' => $vat]
                : ['receiverCountry' => $configuration->sender_country_code, 'receiverVatcode' => $vat] : []),
        ];

        $page = 1;

        do {
            $answer = $this->client->findInvoices($configuration, $direction, [...$filters, 'page' => $page]);

            foreach ((array) ($answer['content'] ?? []) as $item) {
                yield (array) $item;
            }

            $last = (bool) ($answer['last'] ?? true);
            $page++;
        } while (! $last);
    }

    /**
     * Windows of at most the search span of Aruba, from the cursor (or the look-back period) to now.
     *
     * @return list<array{0: CarbonImmutable, 1: CarbonImmutable}>
     */
    private function windows(?CarbonInterface $cursor): array
    {
        $span = max(1, (int) config('aruba_einvoicing.search_window_days', 2));
        $now = CarbonImmutable::now();
        // One hour of overlap: an invoice created while the previous run was reading is not lost.
        $start = $cursor !== null ? CarbonImmutable::instance($cursor)->subHour() : $now->subDays((int) config('aruba_einvoicing.sync_lookback_days', 30));
        $windows = [];

        while ($start->lessThan($now)) {
            $end = $start->addDays($span)->subSecond();
            $end = $end->greaterThan($now) ? $now : $end;
            $windows[] = [$start, $end];
            $start = $end->addSecond();
        }

        return $windows;
    }
}
