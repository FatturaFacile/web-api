<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

/**
 * The only way a plugin reaches the network: HTTPS requests to the hosts the manifest declared and the administrator consented to.
 */
interface PluginHttpClient
{
    /**
     * @param  array{headers?: array<string, string>, query?: array<string, scalar>, json?: array<array-key, mixed>, body?: string}  $options
     * @return array{status: int, headers: array<string, string>, body: string}
     */
    public function request(string $method, string $url, array $options = []): array;
}
