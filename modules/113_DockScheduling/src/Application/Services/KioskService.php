<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use Carbon\CarbonImmutable;
use Modules\DockScheduling\Domain\Enums\AppointmentStatus;
use Modules\DockScheduling\Models\DockAppointment;

/**
 * The multilingual gate kiosk: finds the booking from the scanned QR code or from reference + plate, and checks the truck in with the signed safety
 * acknowledgement and the PPE (DPI) check. The credential selects the tenant, see PublicTenantResolver.
 */
final class KioskService
{
    public function __construct(
        private readonly PublicTenantResolver $resolver,
        private readonly YardService $yard,
        private readonly DockSettingsService $settings,
        private readonly DockSchedulingDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $credentials  qr_code or reference + plate
     * @return array<string, mixed>
     */
    public function lookup(array $credentials): array
    {
        return $this->resolver->withKioskCredentials(
            $this->text($credentials, 'qr_code'),
            $this->text($credentials, 'reference'),
            $this->text($credentials, 'plate'),
            fn (DockAppointment $appointment): array => $this->summary($appointment),
        );
    }

    /**
     * @param  array<string, mixed>  $data  credentials, locale, safety_rules_version, signature_data, ppe, kiosk_id
     * @return array<string, mixed>
     */
    public function checkIn(array $data, ?string $ip): array
    {
        return $this->resolver->withKioskCredentials(
            $this->text($data, 'qr_code'),
            $this->text($data, 'reference'),
            $this->text($data, 'plate'),
            function (DockAppointment $appointment) use ($data, $ip): array {
                $movement = $this->yard->checkIn($appointment, [
                    'locale' => $this->text($data, 'locale'),
                    'safety_rules_version' => (string) $data['safety_rules_version'],
                    'signature_data' => (string) $data['signature_data'],
                    'ppe' => (array) $data['ppe'],
                    'kiosk_id' => $this->text($data, 'kiosk_id'),
                    'ip' => $ip,
                ]);

                $appointment->refresh();

                return [
                    'booking_reference' => $appointment->booking_reference,
                    'tractor_plate' => $appointment->tractor_plate,
                    'waiting_bay' => $movement->assigned_waiting_bay,
                    'gate_check_in_at' => $movement->gate_check_in_at?->toIso8601String(),
                    'status' => $appointment->status,
                    'message' => $this->dictionary->message($this->text($data, 'locale') ?? $appointment->driver_language, 'CHECK_IN_DONE', ['bay' => (string) $movement->assigned_waiting_bay]),
                ];
            },
        );
    }

    /**
     * @return array<string, mixed>
     */
    private function summary(DockAppointment $appointment): array
    {
        $appointment->loadMissing('dock:id,code,name');
        $now = CarbonImmutable::now();
        $start = $appointment->scheduled_start_at;
        $tolerance = $this->settings->current()['late_arrival_tolerance_minutes'];
        $delay = $start !== null ? max(0, intdiv($now->getTimestamp() - $start->getTimestamp(), 60)) : 0;
        $alreadyIn = in_array($appointment->status, [...AppointmentStatus::inYard(), AppointmentStatus::Completed->value], true);

        return [
            'booking_reference' => $appointment->booking_reference,
            'tractor_plate' => $appointment->tractor_plate,
            'trailer_plate' => $appointment->trailer_plate,
            'carrier_company_name' => $appointment->carrier_company_name,
            'driver_name' => $appointment->driver_name,
            'scheduled_start_at' => $start?->toIso8601String(),
            'scheduled_end_at' => $appointment->scheduled_end_at?->toIso8601String(),
            'dock' => $appointment->dock === null ? null : ['code' => $appointment->dock->code, 'name' => $appointment->dock->name],
            'status' => $appointment->status,
            'can_check_in' => $appointment->status === AppointmentStatus::Confirmed->value,
            'already_checked_in' => $alreadyIn,
            'is_early' => $start !== null && $now->lt($start->toImmutable()),
            'is_late' => $delay > $tolerance,
            'delay_minutes' => $delay,
            'driver_language' => $appointment->driver_language,
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function text(array $data, string $key): ?string
    {
        $value = $data[$key] ?? null;

        return is_string($value) && trim($value) !== '' ? trim($value) : null;
    }
}
