<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Ports;

use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * The port to the App IO message service (the Italian citizen app): delivers the payment notice to the debtor identified by the fiscal code.
 */
interface AppIoNotifierInterface
{
    /**
     * @return string The id of the message created in App IO
     *
     * @throws HubException app_io_not_configured (422), app_io_recipient_unknown (422) or gateway_error (502)
     */
    public function notify(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position, string $subject, string $markdown): string;
}
