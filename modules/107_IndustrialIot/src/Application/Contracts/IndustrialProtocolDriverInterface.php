<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Contracts;

use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Models\IoTGateway;

/**
 * Protocol adapter of a gateway: builds the downlink command in the native form of the protocol (OPC-UA node writes, Sparkplug B DCMD, Modbus register
 * map, MTConnect agent command), hands it to the transport and checks the connection settings. The cloud API never reaches into plant networks: the
 * transport is the resilient outbox (machine_downlink_dispatches, status QUEUED) that the edge collector polls and acknowledges.
 */
interface IndustrialProtocolDriverInterface
{
    public function protocol(): ProtocolType;

    /**
     * Native command that loads a part program / recipe on the machine.
     *
     * @param  array<string, scalar|null>  $recipeParameters
     * @return array<string, mixed>
     */
    public function buildDownlinkPayload(IoTGateway $gateway, string $partProgramCode, float $targetQuantity, ?string $workOrderNumber, array $recipeParameters): array;

    /**
     * Static checks of the endpoint and the credentials (no network access from the cloud).
     *
     * @return list<string> problem codes, empty when the configuration is usable
     */
    public function configurationIssues(IoTGateway $gateway): array;
}
