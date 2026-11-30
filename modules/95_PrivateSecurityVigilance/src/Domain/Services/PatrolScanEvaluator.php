<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Services;

use DateTimeImmutable;
use Modules\PrivateSecurityVigilance\Domain\Enums\ScanStatus;

/**
 * Classifies one NFC checkpoint scan against the tour: sequence, time window and geofence.
 *
 * Priority of the status: out of sequence, then geofence mismatch, then early / late / on time. The sequence is valid when the scanned checkpoint is
 * the next one after the highest checkpoint already scanned in the same shift (the first one when nothing was scanned yet).
 */
final class PatrolScanEvaluator
{
    public function __construct(private readonly GeoDistance $geo = new GeoDistance) {}

    /**
     * @param  int  $order  sequence order of the scanned checkpoint
     * @param  int|null  $lastScannedOrder  highest sequence order already scanned in the shift, null when none
     * @param  list<int>  $orders  every sequence order of the tour, ascending
     * @return array{scan_status: ScanStatus, sequence_valid: bool, within_time_window: bool, gps_distance_meters: float|null}
     */
    public function evaluate(
        int $order,
        ?int $lastScannedOrder,
        array $orders,
        DateTimeImmutable $scannedAt,
        DateTimeImmutable $expectedAt,
        int $toleranceMinutes,
        ?float $checkpointLat,
        ?float $checkpointLon,
        int $radiusMeters,
        ?float $scanLat,
        ?float $scanLon,
    ): array {
        $sequenceValid = $order === $this->nextOrder($lastScannedOrder, $orders);
        $distance = $checkpointLat === null || $checkpointLon === null || $scanLat === null || $scanLon === null
            ? null
            : $this->geo->meters($checkpointLat, $checkpointLon, $scanLat, $scanLon);
        $geofenceOk = $distance === null || $distance <= $radiusMeters;
        $deltaSeconds = $scannedAt->getTimestamp() - $expectedAt->getTimestamp();
        $windowSeconds = $toleranceMinutes * 60;
        $withinWindow = abs($deltaSeconds) <= $windowSeconds;

        $status = match (true) {
            ! $sequenceValid => ScanStatus::OUT_OF_SEQUENCE,
            ! $geofenceOk => ScanStatus::GEOFENCE_MISMATCH,
            $deltaSeconds < -$windowSeconds => ScanStatus::EARLY,
            $deltaSeconds > $windowSeconds => ScanStatus::LATE,
            default => ScanStatus::ON_TIME,
        };

        return ['scan_status' => $status, 'sequence_valid' => $sequenceValid, 'within_time_window' => $withinWindow, 'gps_distance_meters' => $distance];
    }

    /**
     * @param  list<int>  $orders
     */
    private function nextOrder(?int $last, array $orders): ?int
    {
        sort($orders);

        foreach ($orders as $order) {
            if ($last === null || $order > $last) {
                return $order;
            }
        }

        return null;
    }
}
