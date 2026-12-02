<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Infrastructure\Gateways;

use Modules\PagoPaEbillHub\Application\Ports\PagoPaGatewayInterface;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * Offline simulator of the national node: it accepts every well formed position and answers with a deterministic id, so the whole flow (publication,
 * notice, receipts, reporting flows) can be exercised without a partner contract. Never used in production (see PagoPaGatewayFactory).
 */
final class SandboxPagoPaGateway implements PagoPaGatewayInterface
{
    public function testConnection(PagoPaIntermediaryConfig $config): array
    {
        return ['ok' => true, 'message' => 'sandbox', 'latency_ms' => 1];
    }

    public function publish(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): string
    {
        return 'SBX-'.substr(hash('sha256', $config->creditor_fiscal_code.'|'.$position->iuv), 0, 16);
    }

    public function cancel(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): void
    {
        // The simulator keeps no state: withdrawing a position is always accepted.
    }
}
