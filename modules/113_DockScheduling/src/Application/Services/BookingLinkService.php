<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use Carbon\CarbonImmutable;
use Endroid\QrCode\QrCode;
use Endroid\QrCode\Writer\SvgWriter;
use Illuminate\Support\Carbon;
use Modules\DockScheduling\Models\DockAppointment;

/**
 * Credentials of an appointment: the unguessable token of the carrier self-booking link (only its SHA-256 is stored), the booking reference printed on the
 * pass and the signed QR code the driver scans at the gate. The QR code carries the reference and an HMAC of it (application key), so a made-up code is
 * rejected before the database is asked.
 */
final class BookingLinkService
{
    private const string ReferenceAlphabet = 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789';

    public function __construct(private readonly DockSettingsService $settings) {}

    /**
     * Issues a new token for the appointment (the previous link stops working) and returns the clear token once.
     *
     * @return array{token: string, path: string, expires_at: string}
     */
    public function issue(DockAppointment $appointment): array
    {
        $token = bin2hex(random_bytes(24));
        $expires = CarbonImmutable::now()->addHours($this->settings->current()['booking_link_ttl_hours']);

        $appointment->booking_token = $this->hash($token);
        $appointment->token_expires_at = Carbon::instance($expires);
        $appointment->save();

        return ['token' => $token, 'path' => '/public/dock-booking/'.$token, 'expires_at' => $expires->toIso8601String()];
    }

    public function hash(string $token): string
    {
        return hash('sha256', $token);
    }

    public function newReference(): string
    {
        do {
            $reference = 'DK-'.$this->chunk(4).'-'.$this->chunk(4);
        } while (DockAppointment::withoutGlobalScopes()->withTrashed()->where('booking_reference', $reference)->exists());

        return $reference;
    }

    public function qrCodeFor(string $reference): string
    {
        return $reference.'.'.$this->signature($reference);
    }

    /**
     * The booking reference of a QR code whose signature is valid, null otherwise.
     */
    public function referenceOfQr(string $code): ?string
    {
        $code = strtoupper(trim($code));
        [$reference, $signature] = array_pad(explode('.', $code, 2), 2, '');

        return $reference !== '' && hash_equals($this->signature($reference), $signature) ? $reference : null;
    }

    /**
     * QR code of the pass as SVG and as data URI.
     *
     * @return array{svg: string, data_uri: string}
     */
    public function qrImage(string $payload): array
    {
        $result = (new SvgWriter)->write(new QrCode(data: $payload, size: 280, margin: 8));

        return ['svg' => $result->getString(), 'data_uri' => $result->getDataUri()];
    }

    private function signature(string $reference): string
    {
        return strtoupper(substr(hash_hmac('sha256', 'dock-qr|'.$reference, (string) config('app.key')), 0, 16));
    }

    private function chunk(int $length): string
    {
        $out = '';

        for ($i = 0; $i < $length; $i++) {
            $out .= self::ReferenceAlphabet[random_int(0, strlen(self::ReferenceAlphabet) - 1)];
        }

        return $out;
    }
}
