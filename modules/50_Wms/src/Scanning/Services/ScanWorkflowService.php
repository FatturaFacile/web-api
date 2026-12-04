<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use Illuminate\Contracts\Container\Container;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;
use Modules\Wms\Scanning\Workflows\GuidedWorkflow;
use Modules\Wms\Scanning\Workflows\InventoryCountWorkflow;
use Modules\Wms\Scanning\Workflows\PackingWorkflow;
use Modules\Wms\Scanning\Workflows\PickingWorkflow;
use Modules\Wms\Scanning\Workflows\PutawayWorkflow;
use Modules\Wms\Scanning\Workflows\ReceivingWorkflow;
use Modules\Wms\Scanning\Workflows\TransferWorkflow;

/**
 * Entry point of the scanning commands and queries: decode a code, resolve it to records, verify one scan of a guided flow
 * (read-only, answers with the feedback directive) and post a step. Every verification is logged for the supervisor console.
 */
final class ScanWorkflowService
{
    /** @var array<string, class-string<GuidedWorkflow>> */
    private const array HANDLERS = [
        'receiving' => ReceivingWorkflow::class,
        'putaway' => PutawayWorkflow::class,
        'picking' => PickingWorkflow::class,
        'packing' => PackingWorkflow::class,
        'inventory_count' => InventoryCountWorkflow::class,
        'transfer' => TransferWorkflow::class,
    ];

    public function __construct(
        private readonly Container $container,
        private readonly ScanDecoder $decoder,
        private readonly ScanResolver $resolver,
        private readonly ScanEventRecorder $events,
    ) {}

    /**
     * Decodes a raw scan (symbology, GS1 application identifiers, EPC...), without any lookup.
     *
     * @param  array<string, mixed>  $context  device_uid, warehouse_id
     * @return array<string, mixed>
     */
    public function decode(string $tenantId, ?string $userId, string $raw, array $context = []): array
    {
        $started = microtime(true);
        $decoded = $this->decoder->decode($raw);
        $this->events->record($tenantId, $userId, $this->context(ScanWorkflow::Lookup, 'decode', $context, $started), $raw, $decoded, null, $this->decodeFeedback($decoded));

        return $decoded->toArray();
    }

    /**
     * Decodes a raw scan and resolves it to the item, lot, serial, bin and load unit it names, with expiry and stock, in one pass.
     *
     * @param  array<string, mixed>  $context  device_uid, warehouse_id
     * @return array<string, mixed>
     */
    public function resolve(string $tenantId, ?string $userId, string $raw, array $context = []): array
    {
        $started = microtime(true);
        $decoded = $this->decoder->decode($raw);
        $resolution = $this->resolver->resolve($decoded, $context['warehouse_id'] ?? null);
        $feedback = $this->resolveFeedback($decoded, $resolution);
        $this->events->record($tenantId, $userId, $this->context(ScanWorkflow::Lookup, 'resolve', $context, $started), $raw, $decoded, $resolution, $feedback);

        return ['decoded' => $decoded->toArray(), 'resolution' => $resolution, 'feedback' => $feedback->toArray()];
    }

    /**
     * Checks one scan of a guided flow without posting anything.
     *
     * @param  array<string, mixed>  $payload  scan, step, warehouse_id, device_uid and the keys of the flow
     * @return array<string, mixed>
     */
    public function verify(string $tenantId, ?string $userId, ScanWorkflow $workflow, array $payload): array
    {
        $started = microtime(true);
        $raw = (string) ($payload['scan'] ?? '');
        $decoded = $this->decoder->decode($raw);
        $resolution = $this->resolver->resolve($decoded, $payload['warehouse_id'] ?? null);
        $outcome = $this->handler($workflow)->verify($payload, $decoded, $resolution);

        $this->events->record($tenantId, $userId, $this->context($workflow, 'verify', $payload, $started), $raw, $decoded, $resolution, $outcome->feedback);

        return $outcome->toArray() + ['decoded' => $decoded->toArray(), 'resolution' => $resolution];
    }

    /**
     * Posts a step of a guided flow. The caller wraps it in the idempotency ledger; a refusal is a ScanRuleViolation.
     *
     * @param  array<string, mixed>  $payload
     *
     * @throws ScanRuleViolation
     */
    public function commit(ScanWorkflow $workflow, array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        return $this->handler($workflow)->commit($payload, $userId, $deviceUid);
    }

    /**
     * Posts a burst of count scans.
     *
     * @param  array<string, mixed>  $payload
     */
    public function burst(array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        /** @var InventoryCountWorkflow $count */
        $count = $this->container->make(InventoryCountWorkflow::class);

        return $count->burst($payload, $userId, $deviceUid);
    }

    public function handler(ScanWorkflow $workflow): GuidedWorkflow
    {
        $class = self::HANDLERS[$workflow->value] ?? null;

        if ($class === null) {
            throw ScanRuleViolation::because('unknown_workflow');
        }

        return $this->container->make($class);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array{workflow: string, operation: string, step: ?string, device_uid: ?string, warehouse_id: ?string, client_event_uuid: ?string, scanned_at: ?string, started_at: float}
     */
    private function context(ScanWorkflow $workflow, string $operation, array $payload, float $started): array
    {
        return [
            'workflow' => $workflow->value,
            'operation' => $operation,
            'step' => isset($payload['step']) ? (string) $payload['step'] : null,
            'device_uid' => isset($payload['device_uid']) ? (string) $payload['device_uid'] : null,
            'warehouse_id' => isset($payload['warehouse_id']) ? (string) $payload['warehouse_id'] : null,
            'client_event_uuid' => isset($payload['client_event_uuid']) ? (string) $payload['client_event_uuid'] : null,
            'scanned_at' => isset($payload['scanned_at']) ? (string) $payload['scanned_at'] : null,
            'started_at' => $started,
        ];
    }

    private function decodeFeedback(DecodedScan $decoded): ScanFeedback
    {
        return match (true) {
            $decoded->errors !== [] => ScanFeedback::warning('decode_issues', null, ['count' => count($decoded->errors)]),
            default => ScanFeedback::success('decoded'),
        };
    }

    /**
     * @param  array<string, mixed>  $resolution
     */
    private function resolveFeedback(DecodedScan $decoded, array $resolution): ScanFeedback
    {
        return match (true) {
            $resolution['resolved'] !== true => ScanFeedback::warning('not_found'),
            $resolution['expiry']['status'] === 'expired' => ScanFeedback::error('expired', null, ['date' => (string) $resolution['expiry']['date']]),
            $resolution['expiry']['status'] === 'near_expiry' => ScanFeedback::warning('near_expiry', null, ['days' => (string) $resolution['expiry']['days_left']]),
            $decoded->errors !== [] => ScanFeedback::warning('decode_issues', null, ['count' => count($decoded->errors)]),
            default => ScanFeedback::success('resolved'),
        };
    }
}
