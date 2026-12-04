<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Commands\ReceiveAndInspectRmaItemsCommand;
use Modules\RmaEngine\Application\Contracts\ReturnInventoryGateway;
use Modules\RmaEngine\Application\Services\RmaStateMachine;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Domain\Enums\InspectionDisposition;
use Modules\RmaEngine\Domain\Enums\RmaDocumentType;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaAuthorizationLine;
use Modules\RmaEngine\Models\RmaInspectionLog;
use Modules\RmaEngine\Models\RmaLinkedDocument;

/**
 * Receives the returned goods and inspects them line by line. The disposition decides the stock effect: sellable goods go back to a sellable
 * location (Mod 051), repairable goods to the quarantine / repair bay (Mod 066), unusable goods are written off (Mod 066) and goods that belong
 * to the supplier are received and drafted as a back-to-back supplier return (Mod 047).
 */
final readonly class ReceiveAndInspectRmaItemsHandler
{
    public function __construct(private RmaStateMachine $machine, private ReturnInventoryGateway $inventory) {}

    public function handle(ReceiveAndInspectRmaItemsCommand $command): RmaAuthorization
    {
        return DB::transaction(function () use ($command): RmaAuthorization {
            $rma = RmaAuthorization::query()->with('lines')->whereKey($command->rmaId)->lockForUpdate()->firstOrFail();
            $input = collect($command->lines)->keyBy(static fn (array $line): string => (string) $line['line_id']);

            foreach ($input->keys() as $lineId) {
                if (! $rma->lines->contains('id', $lineId)) {
                    throw RmaError::on('lines', 'inspect.line_not_of_rma');
                }
            }

            if ($command->warehouseId !== null) {
                $rma->update(['warehouse_id' => $command->warehouseId]);
            }

            if (in_array($rma->status, [RmaStatus::Approved, RmaStatus::InTransit], true)) {
                $this->receive($rma, $input->all(), $command);
            }

            if ($rma->status === RmaStatus::Received && $this->hasDispositions($rma, $input->all())) {
                $this->inspect($rma, $input->all(), $command);
            }

            if (! in_array($rma->status, [RmaStatus::Received, RmaStatus::Inspected], true)) {
                throw RmaError::on('status', 'inspect.not_receivable', ['status' => $rma->status->value]);
            }

            return $rma->refresh()->load('lines');
        });
    }

    /**
     * @param  array<string, array<string, mixed>>  $input
     */
    private function receive(RmaAuthorization $rma, array $input, ReceiveAndInspectRmaItemsCommand $command): void
    {
        $any = false;

        foreach ($rma->lines as $line) {
            $received = Decimal::round($input[(string) $line->id]['received_qty'] ?? $line->approved_qty, 4);

            if (Decimal::compare($received, '0') < 0 || Decimal::compare($received, $line->approved_qty) > 0) {
                throw RmaError::on('lines', 'inspect.received_exceeds', ['line' => (string) $line->description]);
            }

            $any = $any || Decimal::isPositive($received);
            $line->update(['received_qty' => $received]);

            if (Decimal::isPositive($received)) {
                RmaInspectionLog::create([
                    'tenant_id' => $rma->tenant_id,
                    'rma_id' => $rma->id,
                    'rma_line_id' => $line->id,
                    'action' => RmaInspectionLog::ActionReceive,
                    'source' => $command->source,
                    'quantity' => $received,
                    'operator_id' => $command->userId,
                ]);
            }
        }

        if (! $any) {
            throw RmaError::on('lines', 'inspect.nothing_received');
        }

        $this->machine->transition($rma, RmaStatus::Received, $command->userId, null, ['source' => $command->source]);
    }

    /**
     * Inspection runs when this call carries a disposition for at least one line; a line that arrived but has none (here or stored) is an error.
     *
     * @param  array<string, array<string, mixed>>  $input
     */
    private function hasDispositions(RmaAuthorization $rma, array $input): bool
    {
        return collect($input)->contains(static fn (array $line): bool => ! empty($line['disposition']));
    }

    /**
     * @param  array<string, array<string, mixed>>  $input
     */
    private function inspect(RmaAuthorization $rma, array $input, ReceiveAndInspectRmaItemsCommand $command): void
    {
        foreach ($rma->lines as $line) {
            if (! Decimal::isPositive($line->received_qty)) {
                continue;
            }

            $data = $input[(string) $line->id] ?? null;

            if ($data === null || empty($data['disposition'])) {
                throw RmaError::on('lines', 'inspect.disposition_required', ['line' => (string) $line->description]);
            }

            $disposition = InspectionDisposition::from((string) $data['disposition']);
            $warehouseId = $data['warehouse_id'] ?? $command->warehouseId ?? $rma->warehouse_id;

            if (! empty($data['supplier_id'])) {
                $line->supplier_id = (string) $data['supplier_id'];
            }

            $result = $this->book($rma, $line, $disposition, (string) $line->received_qty, $warehouseId, $command->userId);
            $photos = array_values(array_merge($line->photo_attachments ?? [], $data['photos'] ?? []));
            $line->update([
                'inspection_disposition' => $disposition,
                'disposition_warehouse_id' => $result->meta['warehouse_id'] ?? $warehouseId,
                'inspection_notes' => $data['notes'] ?? null,
                'supplier_id' => $line->supplier_id,
                'photo_attachments' => $photos === [] ? null : $photos,
            ]);

            $log = RmaInspectionLog::create([
                'tenant_id' => $rma->tenant_id,
                'rma_id' => $rma->id,
                'rma_line_id' => $line->id,
                'action' => RmaInspectionLog::ActionInspect,
                'source' => $command->source,
                'quantity' => $line->received_qty,
                'disposition' => $disposition->value,
                'photos' => $data['photos'] ?? null,
                'notes' => $data['notes'] ?? null,
                'stock_movement_id' => $this->movementId($disposition, $result),
                'supplier_return_id' => $disposition === InspectionDisposition::ReturnToSupplier ? $result->documentId : null,
                'operator_id' => $command->userId,
            ]);

            $this->link($rma, $line, $disposition, $result, (string) $log->id);
        }

        $this->machine->transition($rma, RmaStatus::Inspected, $command->userId, null, ['source' => $command->source]);
    }

    private function book(RmaAuthorization $rma, RmaAuthorizationLine $line, InspectionDisposition $disposition, string $quantity, ?string $warehouseId, ?string $userId): GatewayResult
    {
        return match ($disposition) {
            InspectionDisposition::RestockSellable => $this->inventory->restock($rma, $line, $quantity, $warehouseId),
            InspectionDisposition::QuarantineRepair => $this->inventory->quarantine($rma, $line, $quantity, $warehouseId),
            InspectionDisposition::ScrapWriteOff => $this->inventory->scrap($rma, $line, $quantity, $warehouseId),
            InspectionDisposition::ReturnToSupplier => $this->inventory->returnToSupplier($rma, $line, $quantity, $warehouseId, $userId),
        };
    }

    private function movementId(InspectionDisposition $disposition, GatewayResult $result): ?string
    {
        return $disposition === InspectionDisposition::ReturnToSupplier ? ($result->meta['stock_movement_id'] ?? null) : $result->documentId;
    }

    private function link(RmaAuthorization $rma, RmaAuthorizationLine $line, InspectionDisposition $disposition, GatewayResult $result, string $logId): void
    {
        $movementId = $this->movementId($disposition, $result);

        if ($movementId !== null) {
            RmaLinkedDocument::create([
                'tenant_id' => $rma->tenant_id,
                'rma_id' => $rma->id,
                'rma_line_id' => $line->id,
                'document_type' => RmaDocumentType::StockMovement,
                'document_id' => $movementId,
                'reference' => $rma->rma_number,
                'meta' => ['disposition' => $disposition->value, 'inspection_log_id' => $logId],
            ]);
        }

        if ($disposition === InspectionDisposition::ReturnToSupplier) {
            RmaLinkedDocument::create([
                'tenant_id' => $rma->tenant_id,
                'rma_id' => $rma->id,
                'rma_line_id' => $line->id,
                'document_type' => RmaDocumentType::SupplierReturn,
                'document_id' => $result->documentId,
                'reference' => $result->reference,
                'meta' => ['supplier_id' => $result->meta['supplier_id'] ?? null],
            ]);
        }
    }
}
