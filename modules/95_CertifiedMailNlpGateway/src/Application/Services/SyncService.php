<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use Modules\CertifiedMailNlpGateway\Domain\Enums\ConnectionStatus;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Throwable;

/**
 * Polls an account: reads the messages since the stored cursor, ingests them oldest first and advances the cursor over the messages that were stored. When a
 * message cannot be ingested the sync stops there (the cursor stays before it, so the act is retried at the next poll instead of being skipped) and the
 * failure is shown on the account.
 */
final class SyncService
{
    public function __construct(private readonly ConnectorRegistry $connectors, private readonly EnvelopeIngestionService $ingestion) {}

    /**
     * @return array{fetched: int, new_messages: int, receipts: int, errors: list<string>}
     */
    public function sync(CertifiedMailAccount $account): array
    {
        $summary = ['fetched' => 0, 'new_messages' => 0, 'receipts' => 0, 'errors' => []];

        try {
            $result = $this->connectors->for($account->provider_type)->fetch($account);
        } catch (CertifiedMailException $exception) {
            $this->fail($account, $exception->getMessage());

            return [...$summary, 'errors' => [$exception->getMessage()]];
        } catch (Throwable $exception) {
            report($exception);
            $this->fail($account, 'connection_unreachable');

            return [...$summary, 'errors' => ['connection_unreachable']];
        }

        $lastUid = $result->lastUid;
        $completed = true;
        $stoppedAt = null;

        foreach ($result->messages as $fetched) {
            $summary['fetched']++;

            try {
                $outcome = $this->ingestion->ingest($account, $fetched)['outcome'];
            } catch (Throwable $exception) {
                report($exception);
                $summary['errors'][] = 'ingest_failed';
                $completed = false;
                $stoppedAt = $fetched->uid;

                break;
            }

            if ($outcome === EnvelopeIngestionService::CREATED) {
                $summary['new_messages']++;
            } elseif ($outcome === EnvelopeIngestionService::RECEIPT) {
                $summary['receipts']++;
            }
        }

        $cursor = $completed ? $lastUid : max(0, ($stoppedAt ?? 1) - 1);
        $account->forceFill([
            'last_uid' => $cursor > 0 || $result->uidValidity !== null ? $cursor : $account->last_uid,
            'uid_validity' => $result->uidValidity ?? $account->uid_validity,
            'api_watermark' => $completed ? ($result->watermark ?? $account->api_watermark) : $account->api_watermark,
            'last_sync_at' => now(),
            'connection_status' => $completed ? ConnectionStatus::Ok : ConnectionStatus::Failed,
            'last_error' => $completed ? null : 'ingest_failed',
        ])->save();

        return $summary;
    }

    private function fail(CertifiedMailAccount $account, string $error): void
    {
        $account->forceFill(['connection_status' => ConnectionStatus::Failed, 'last_error' => $error, 'last_sync_at' => now()])->save();
    }
}
