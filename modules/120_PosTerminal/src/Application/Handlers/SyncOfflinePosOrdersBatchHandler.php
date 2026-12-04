<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use Illuminate\Validation\ValidationException;
use Modules\PosTerminal\Application\Commands\CompletePosOrderCommand;
use Modules\PosTerminal\Application\Commands\RecordCashInOutDropCommand;
use Modules\PosTerminal\Application\Commands\SyncOfflinePosOrdersBatchCommand;
use Modules\PosTerminal\Domain\Enums\SyncStatus;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Throwable;

/**
 * SyncOfflinePosOrdersBatchCommand: replays the queued orders sequentially (oldest first), each in its own transaction and idempotently by
 * `client_offline_uuid`, then the cash movements (they may depend on the cash of the orders). A failing or conflicting order never fails the
 * batch: every uuid gets its own status.
 */
final readonly class SyncOfflinePosOrdersBatchHandler
{
    public function __construct(private CompletePosOrderHandler $orders, private RecordCashInOutDropHandler $movements) {}

    /**
     * @return array{results: list<array<string, mixed>>, cash_movement_results: list<array<string, mixed>>}
     */
    public function handle(SyncOfflinePosOrdersBatchCommand $command): array
    {
        $orders = $command->orders;
        usort($orders, static fn (array $a, array $b): int => strcmp((string) ($a['issued_at'] ?? ''), (string) ($b['issued_at'] ?? '')));

        $results = [];

        foreach ($orders as $order) {
            $uuid = (string) $order['client_offline_uuid'];

            try {
                $outcome = $this->orders->handle(new CompletePosOrderCommand($order, $command->userId, true));
                $results[] = [
                    'client_offline_uuid' => $uuid,
                    'status' => $outcome->status->value,
                    'order_id' => (string) $outcome->order->id,
                    'order_number' => $outcome->order->order_number,
                    'conflicts' => $outcome->conflicts,
                ];
            } catch (PosException $e) {
                $results[] = ['client_offline_uuid' => $uuid, 'status' => SyncStatus::FAILED->value, 'code' => $e->errorCode(), 'message' => $e->detail()];
            } catch (ValidationException $e) {
                $results[] = ['client_offline_uuid' => $uuid, 'status' => SyncStatus::FAILED->value, 'code' => 'validation', 'message' => (string) collect($e->errors())->flatten()->first()];
            } catch (Throwable $e) {
                report($e);
                $results[] = ['client_offline_uuid' => $uuid, 'status' => SyncStatus::FAILED->value, 'code' => 'unexpected', 'message' => $e->getMessage()];
            }
        }

        $movementResults = [];

        foreach ($command->cashMovements as $movement) {
            $uuid = (string) $movement['client_offline_uuid'];

            try {
                $outcome = $this->movements->handle(new RecordCashInOutDropCommand((string) $movement['pos_session_id'], $movement, $command->userId));
                $movementResults[] = [
                    'client_offline_uuid' => $uuid,
                    'status' => $outcome['created'] ? SyncStatus::SYNCED->value : SyncStatus::ALREADY_SYNCED->value,
                    'id' => (string) $outcome['movement']->id,
                ];
            } catch (PosException $e) {
                $movementResults[] = ['client_offline_uuid' => $uuid, 'status' => SyncStatus::FAILED->value, 'code' => $e->errorCode(), 'message' => $e->detail()];
            } catch (Throwable $e) {
                report($e);
                $movementResults[] = ['client_offline_uuid' => $uuid, 'status' => SyncStatus::FAILED->value, 'code' => 'unexpected', 'message' => $e->getMessage()];
            }
        }

        return ['results' => $results, 'cash_movement_results' => $movementResults];
    }
}
