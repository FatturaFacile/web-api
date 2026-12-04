<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Ports;

use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * The port to the pagoPA national node through the technical partner of the creditor institution (GPD, ACA) or to the sandbox simulator.
 */
interface PagoPaGatewayInterface
{
    /**
     * Verifies the credentials and the reachability of the partner. Never throws: a failure is a result.
     *
     * @return array{ok: bool, message: string, latency_ms: int|null}
     */
    public function testConnection(PagoPaIntermediaryConfig $config): array;

    /**
     * Creates or updates the debt position (and its installments) on the platform. The IUV makes a repeated call idempotent.
     *
     * @return string The identifier the platform gave the position (ACA / GPD id)
     *
     * @throws HubException gateway_error (502) when the partner cannot be reached or refuses the position
     */
    public function publish(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): string;

    /**
     * Withdraws a position that has not been paid.
     *
     * @throws HubException
     */
    public function cancel(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): void;
}
