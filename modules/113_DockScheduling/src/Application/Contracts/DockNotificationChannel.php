<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Contracts;

use Modules\DockScheduling\Models\DockAppointment;

/**
 * A channel that tells a driver to go to the dock: SMS, WhatsApp or the yard display. A new provider is a new implementation.
 */
interface DockNotificationChannel
{
    /**
     * `sms`, `whatsapp` or `display`.
     */
    public function name(): string;

    /**
     * @return array{status: string, detail: string} sent | queued | displayed | skipped | failed
     */
    public function send(DockAppointment $appointment, string $message): array;
}
