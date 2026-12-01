<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

use Illuminate\Support\Facades\Log;
use Modules\PagoPaEbillHub\Application\Services\AppIoNoticeNotifier;
use Modules\PagoPaEbillHub\Application\Services\DebtPositionService;
use Modules\PagoPaEbillHub\Application\Services\PagoPaNoticePdfGenerator;
use Modules\PagoPaEbillHub\Domain\Enums\GpdSyncStatus;
use Modules\PagoPaEbillHub\Domain\Events\PagoPaDebtPositionPublished;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Infrastructure\Gateways\PagoPaGatewayFactory;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use Throwable;

/**
 * Batch publication: for every position (an existing draft, or a new one opened for an invoice) the identifiers already exist (SANP rules were checked
 * when the position was created), the position is published to the national node (outside any database transaction), its notice PDF is generated and
 * stored, the invoice is told (event for the courtesy PDF / SDI attachment) and, on request, the debtor is notified in App IO. One failing position
 * never stops the batch: it is reported with its error code and stays a draft to retry.
 */
final class PublishPagoPaDebtPositionsBatchHandler
{
    public function __construct(
        private readonly DebtPositionService $positions,
        private readonly PagoPaGatewayFactory $gateways,
        private readonly PagoPaNoticePdfGenerator $notices,
        private readonly AppIoNoticeNotifier $appIo,
    ) {}

    /**
     * @return array{published: int, failed: list<array{id: string|null, invoice_id: string|null, code: string}>, items: list<PagoPaDebtPosition>, app_io_failed: list<array{id: string, code: string}>}
     *
     * @throws HubException config_not_found, config_inactive
     */
    public function handle(PublishPagoPaDebtPositionsBatchCommand $command): array
    {
        $config = PagoPaIntermediaryConfig::query()->find($command->configId) ?? throw HubException::because('config_not_found', [], 404);

        if (! $config->is_active) {
            throw HubException::because('config_inactive');
        }

        $result = ['published' => 0, 'failed' => [], 'items' => [], 'app_io_failed' => []];

        foreach ($this->targets($command) as $target) {
            try {
                $position = $target instanceof PagoPaDebtPosition ? $target : $this->positions->create(['config_id' => $config->id, 'invoice_id' => $target], $command->userId);
                $published = $this->publish($config, $position);
            } catch (HubException $e) {
                $result['failed'][] = $this->failure($target, $e->errorCode());

                continue;
            } catch (Throwable $e) {
                Log::warning('pagopa publication failed', ['target' => is_string($target) ? $target : $target->id, 'error' => $e->getMessage()]);
                $result['failed'][] = $this->failure($target, 'gateway_error');

                continue;
            }

            $result['published']++;
            $result['items'][] = $published;

            if ($command->notifyAppIo) {
                try {
                    $this->appIo->notify($config, $published);
                } catch (HubException $e) {
                    $result['app_io_failed'][] = ['id' => (string) $published->id, 'code' => $e->errorCode()];
                }
            }
        }

        return $result;
    }

    /**
     * @return list<PagoPaDebtPosition|string> existing positions, then the invoice ids that still need one
     */
    private function targets(PublishPagoPaDebtPositionsBatchCommand $command): array
    {
        $targets = [];

        if ($command->ids !== []) {
            foreach (PagoPaDebtPosition::query()->where('config_id', $command->configId)->whereIn('id', $command->ids)->get() as $position) {
                $targets[] = $position;
            }
        }

        foreach ($command->invoiceIds as $invoiceId) {
            $existing = $this->positions->findByInvoice($invoiceId);
            $targets[] = $existing !== null && $existing->config_id === $command->configId ? $existing : $invoiceId;
        }

        return $targets;
    }

    /**
     * @throws HubException
     */
    private function publish(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): PagoPaDebtPosition
    {
        if (! in_array($position->gpd_sync_status, [GpdSyncStatus::Draft, GpdSyncStatus::PendingPublish, GpdSyncStatus::Updated, GpdSyncStatus::Published], true)) {
            throw HubException::because('position_not_publishable', [], 409);
        }

        $previous = $position->gpd_sync_status;
        $republish = in_array($previous, [GpdSyncStatus::Published, GpdSyncStatus::Updated], true);
        $position->forceFill(['gpd_sync_status' => GpdSyncStatus::PendingPublish])->save();
        $position->load(['installments', 'config']);

        try {
            $externalId = $this->gateways->gateway($config)->publish($config, $position);
        } catch (HubException $e) {
            $position->forceFill(['gpd_sync_status' => $republish ? $previous : GpdSyncStatus::Draft])->save();

            throw $e;
        }

        $position->forceFill(['gpd_sync_status' => $republish ? GpdSyncStatus::Updated : GpdSyncStatus::Published, 'aca_external_id' => $externalId, 'gpd_published_at' => now()])->save();
        $this->notices->store($position);

        event(new PagoPaDebtPositionPublished((string) $position->id, $position->invoice_id, (string) $position->tenant_id));

        return $position->refresh()->load('installments');
    }

    /**
     * @return array{id: string|null, invoice_id: string|null, code: string}
     */
    private function failure(PagoPaDebtPosition|string $target, string $code): array
    {
        return $target instanceof PagoPaDebtPosition
            ? ['id' => (string) $target->id, 'invoice_id' => $target->invoice_id, 'code' => $code]
            : ['id' => null, 'invoice_id' => $target, 'code' => $code];
    }
}
