<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Listeners;

use Modules\ItalianVat\Events\PlafondExceeded;
use Modules\Platform\Services\TenantNotifier;
use Throwable;

/**
 * Alerts the users of the tenant that the plafond of the habitual exporter was exceeded. The notification dispatcher
 * applies preferences, quiet hours and digest; a failure to notify never fails the evaluation that raised the event.
 */
final readonly class NotifyPlafondExceededListener
{
    public function __construct(private TenantNotifier $notifier) {}

    public function handle(PlafondExceeded $event): void
    {
        try {
            $this->notifier->notify(
                $event->tenantId,
                'billing',
                __('italian_vat.exporter_plafond.alert_title', ['excess' => $event->excess]),
                __('italian_vat.exporter_plafond.alert_body', [
                    'used' => $event->used,
                    'plafond' => $event->plafond,
                    'excess' => $event->excess,
                    'deadline' => $event->regularizationDeadline,
                ]),
                '/italian-vat/plafond',
            );
        } catch (Throwable $exception) {
            report($exception);
        }
    }
}
