<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Support;

use Carbon\CarbonInterface;
use Illuminate\Support\Carbon;

/**
 * Agenzia delle Entrate does not take receipts between 23:55 and 00:00 (Europe/Rome): documents sent in the window are queued
 * by the service and reach the Agency after midnight. The UI shows a notice and the receipt keeps the moment it was warned.
 */
final class ReceiptQueueWindow
{
    public static function isActive(?CarbonInterface $at = null): bool
    {
        $timezone = (string) config('openapi_invoice.receipts_queue_window.timezone', 'Europe/Rome');
        $local = ($at !== null ? Carbon::instance($at) : Carbon::now())->setTimezone($timezone);
        [$fromHour, $fromMinute] = array_map('intval', explode(':', (string) config('openapi_invoice.receipts_queue_window.from', '23:55')));

        return ($local->hour * 60 + $local->minute) >= ($fromHour * 60 + $fromMinute);
    }

    /**
     * @return array{active: bool, timezone: string, from: string, to: string}
     */
    public static function describe(?CarbonInterface $at = null): array
    {
        return [
            'active' => self::isActive($at),
            'timezone' => (string) config('openapi_invoice.receipts_queue_window.timezone', 'Europe/Rome'),
            'from' => (string) config('openapi_invoice.receipts_queue_window.from', '23:55'),
            'to' => (string) config('openapi_invoice.receipts_queue_window.to', '00:00'),
        ];
    }
}
