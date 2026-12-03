<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Enums;

use Modules\IndustrialIot\Domain\Enums\Concerns\HasValues;

/**
 * Industrial protocol a gateway speaks with its machine.
 */
enum ProtocolType: string
{
    use HasValues;

    case OPC_UA = 'OPC_UA';
    case MQTT_SPARKPLUG_B = 'MQTT_SPARKPLUG_B';
    case MODBUS_TCP = 'MODBUS_TCP';
    case MTCONNECT = 'MTCONNECT';

    /** Scheme prefixes the endpoint of the protocol may start with (empty: a bare host or topic is accepted). */
    public function endpointPattern(): string
    {
        return match ($this) {
            self::OPC_UA => '~^opc\.tcp://[^\s/]+(:\d+)?(/\S*)?$~i',
            self::MQTT_SPARKPLUG_B => '~^(mqtts?://[^\s/]+(:\d+)?/)?spBv1\.0/[^\s]+$~',
            self::MODBUS_TCP => '~^(modbus(\+tcp)?://)?[^\s/:]+(:\d+)?(/\d{1,3})?$~i',
            self::MTCONNECT => '~^https?://[^\s/]+(:\d+)?(/\S*)?$~i',
        };
    }

    /** The endpoint is transported over a channel the driver can secure (TLS) when it uses one of these schemes. */
    public function isEncryptedEndpoint(string $endpoint): bool
    {
        $endpoint = strtolower($endpoint);

        return match ($this) {
            self::OPC_UA => str_contains($endpoint, 'opc.tcp') && str_contains($endpoint, 'securitymode=sign'),
            self::MQTT_SPARKPLUG_B => str_starts_with($endpoint, 'mqtts://'),
            self::MODBUS_TCP => str_starts_with($endpoint, 'modbus+tls://') || str_contains($endpoint, ':802'),
            self::MTCONNECT => str_starts_with($endpoint, 'https://'),
        };
    }
}
