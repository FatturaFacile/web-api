<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Workflows;

use App\Services\Tenancy\TenantContext;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Services\ScanDecoder;
use Modules\Wms\Scanning\Services\ScanResolver;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;

/**
 * Shared steps of the guided flows: decoding and resolving a scan, finding a bin by what was scanned, the scanned quantity
 * and the checks every flow makes on an item (known, not expired, lot and serial rules).
 */
abstract class AbstractWorkflow implements GuidedWorkflow
{
    public function __construct(
        protected readonly ScanDecoder $decoder,
        protected readonly ScanResolver $resolver,
    ) {}

    /**
     * Runs a check that may refuse the scan and turns the refusal into the outcome of the verification.
     *
     * @param  callable(): ScanOutcome  $check
     */
    protected function verified(callable $check): ScanOutcome
    {
        try {
            return $check();
        } catch (ScanRuleViolation $violation) {
            return new ScanOutcome($violation->feedback);
        }
    }

    protected function tenantId(): string
    {
        return (string) app(TenantContext::class)->getTenantId();
    }

    /**
     * The bin a scanned code names (its barcode or its code).
     *
     * @throws ScanRuleViolation
     */
    protected function bin(string $code): WarehouseBin
    {
        $code = trim($code);
        $bin = $code === '' ? null : WarehouseBin::query()->with('rack.aisle.zone')->where(static fn ($query) => $query->where('barcode', $code)->orWhere('code', $code))->first();

        if ($bin === null) {
            throw ScanRuleViolation::because('unknown_bin', ['code' => $code]);
        }

        if ($bin->is_locked) {
            throw ScanRuleViolation::because('bin_locked', ['code' => (string) $bin->code]);
        }

        return $bin;
    }

    /**
     * The quantity of the scan: the one typed, else the count the code carries (AI 30 / 37), else one unit.
     *
     * @param  array<string, mixed>  $payload
     */
    protected function quantity(array $payload, ?DecodedScan $scan = null): string
    {
        $value = $payload['quantity'] ?? $scan?->count() ?? '1';

        return is_numeric($value) ? (string) $value : '1';
    }

    /**
     * The item of a resolved scan, refusing unknown and expired ones. Returns the warning codes that do not stop the flow.
     *
     * @param  array<string, mixed>  $resolution
     * @return list<string>
     *
     * @throws ScanRuleViolation
     */
    protected function assertItemUsable(array $resolution): array
    {
        if ($resolution['item'] === null) {
            throw ScanRuleViolation::because('unknown_item');
        }

        $warnings = [];
        $expiry = $resolution['expiry'];

        if ($expiry['status'] === 'expired') {
            throw ScanRuleViolation::because('expired', ['date' => (string) $expiry['date']], ['expiry' => $expiry]);
        }

        if ($expiry['status'] === 'near_expiry') {
            $warnings[] = 'near_expiry';
        }

        if (($resolution['lot']['is_quarantined'] ?? false) === true) {
            $warnings[] = 'lot_quarantined';
        }

        return $warnings;
    }

    /**
     * The outcome of a successful check: success, or the first warning when the scan passed with one.
     *
     * @param  list<string>  $warnings
     * @param  array<string, mixed>  $replace
     * @param  array<string, mixed>  $data
     */
    protected function passed(string $successCode, array $warnings, ?string $next, array $replace = [], array $data = []): ScanOutcome
    {
        $details = $data === [] ? [] : $data;

        if ($warnings !== []) {
            return new ScanOutcome(ScanFeedback::warning($warnings[0], $next, $replace, ['warnings' => $warnings] + $details), $data);
        }

        return new ScanOutcome(ScanFeedback::success($successCode, $next, $replace, $details), $data);
    }

    /**
     * A decoded scan and its records for a raw code.
     *
     * @return array{0: DecodedScan, 1: array<string, mixed>}
     */
    protected function read(string $raw, ?string $warehouseId = null): array
    {
        $decoded = $this->decoder->decode($raw);

        return [$decoded, $this->resolver->resolve($decoded, $warehouseId)];
    }
}
