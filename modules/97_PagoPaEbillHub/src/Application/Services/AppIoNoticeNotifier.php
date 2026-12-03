<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Infrastructure\Gateways\PagoPaGatewayFactory;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * Tells the debtor about a payment notice in App IO and keeps the message id on the position. A debtor without fiscal code cannot be reached.
 */
final class AppIoNoticeNotifier
{
    public function __construct(private readonly PagoPaGatewayFactory $gateways) {}

    /**
     * @throws HubException app_io_recipient_unknown, app_io_not_configured, gateway_error
     */
    public function notify(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): PagoPaDebtPosition
    {
        if ($position->debtor_fiscal_code === null || $position->debtor_fiscal_code === '') {
            throw HubException::because('app_io_recipient_unknown');
        }

        $subject = __('pagopa_ebill_hub.app_io.subject', ['creditor' => $config->creditor_name]);
        $body = __('pagopa_ebill_hub.app_io.body', [
            'amount' => number_format($position->amount_cents / 100, 2, ',', '.'),
            'due_date' => $position->due_date->format('d/m/Y'),
            'notice' => $position->notice_number,
        ]);

        $messageId = $this->gateways->appIo($config)->notify($config, $position, $subject, $body);
        $position->forceFill(['app_io_message_id' => $messageId, 'app_io_notified_at' => now()])->save();

        return $position;
    }
}
