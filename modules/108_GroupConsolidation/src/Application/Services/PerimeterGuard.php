<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use Modules\GroupConsolidation\Domain\Enums\PerimeterStatus;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Models\ConsAuditEvent;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * Lookup of a perimeter inside the active company, the edit lock of a finalized perimeter and the audit events.
 */
final class PerimeterGuard
{
    public function find(string $id): ConsPerimeter
    {
        $perimeter = ConsPerimeter::query()->whereKey($id)->first();

        if ($perimeter === null) {
            throw GroupConsolidationException::notFound('perimeter_not_found');
        }

        return $perimeter;
    }

    public function findNode(string $nodeId): ConsSubsidiaryNode
    {
        $node = ConsSubsidiaryNode::query()->whereKey($nodeId)->first();

        if ($node === null) {
            throw GroupConsolidationException::notFound('node_not_found');
        }

        return $node;
    }

    /**
     * The inputs of a finalized perimeter are frozen.
     */
    public function assertEditable(ConsPerimeter $perimeter): void
    {
        if ($perimeter->status === PerimeterStatus::Finalized) {
            throw GroupConsolidationException::conflict('perimeter_finalized');
        }
    }

    /**
     * An input changed: the stored results are stale, the perimeter goes back to draft until the next run.
     */
    public function markStale(ConsPerimeter $perimeter): void
    {
        $this->assertEditable($perimeter);

        if ($perimeter->status !== PerimeterStatus::Draft) {
            $perimeter->update(['status' => PerimeterStatus::Draft, 'executed_at' => null]);
        }
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    public function audit(ConsPerimeter $perimeter, string $action, array $payload = [], ?string $userId = null): void
    {
        ConsAuditEvent::query()->create([
            'tenant_id' => $perimeter->tenant_id,
            'perimeter_id' => $perimeter->id,
            'user_id' => $userId,
            'action' => $action,
            'payload' => $payload === [] ? null : $payload,
        ]);
    }
}
