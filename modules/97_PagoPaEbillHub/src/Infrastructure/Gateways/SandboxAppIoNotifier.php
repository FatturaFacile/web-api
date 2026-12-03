<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Infrastructure\Gateways;

use Modules\PagoPaEbillHub\Application\Ports\AppIoNotifierInterface;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * Offline simulator of App IO: a debtor with a well formed fiscal code gets a deterministic message id; anything else is "not an App IO user".
 */
final class SandboxAppIoNotifier implements AppIoNotifierInterface
{
    public function notify(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position, string $subject, string $markdown): string
    {
        $fiscalCode = strtoupper((string) $position->debtor_fiscal_code);

        if (! preg_match('/^[A-Z]{6}\d{2}[A-Z]\d{2}[A-Z]\d{3}[A-Z]$/', $fiscalCode)) {
            throw HubException::because('app_io_recipient_unknown');
        }

        return 'APPIO-'.substr(hash('sha256', $config->id.'|'.$position->notice_number), 0, 20);
    }
}
