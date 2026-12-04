<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Domain\Enums;

/**
 * Aruba environments (chapter 2): the demo one has the SDI simulator, the production one talks to the real SDI.
 */
enum ArubaEnvironment: string
{
    case Demo = 'demo';
    case Production = 'production';

    public function authUrl(): string
    {
        return rtrim((string) config("aruba_einvoicing.environments.{$this->value}.auth_url"), '/');
    }

    public function wsUrl(): string
    {
        return rtrim((string) config("aruba_einvoicing.environments.{$this->value}.ws_url"), '/');
    }

    public function hasSimulator(): bool
    {
        return $this === self::Demo;
    }
}
