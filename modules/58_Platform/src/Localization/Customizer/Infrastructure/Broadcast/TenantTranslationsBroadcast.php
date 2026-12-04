<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Broadcast;

use Illuminate\Broadcasting\InteractsWithSockets;
use Illuminate\Broadcasting\PrivateChannel;
use Illuminate\Contracts\Broadcasting\ShouldBroadcast;
use Illuminate\Foundation\Events\Dispatchable;

/**
 * Pushed on the private channel `tenant.{tenantId}.translations` whenever the effective texts of the tenant change, so every open
 * Web, WPF and Mobile session refreshes its dictionary live, without reloading. `newETag` and `versionHash` are those of the first
 * changed locale; `etags` and `versionHashes` hold one per locale code.
 */
final class TenantTranslationsBroadcast implements ShouldBroadcast
{
    use Dispatchable, InteractsWithSockets;

    public const int MAX_KEYS = 500;

    /**
     * @param  list<string>  $localeCodes
     * @param  list<string>  $updatedKeys
     * @param  array<string, string>  $versionHashes
     * @param  array<string, string>  $etags
     */
    public function __construct(
        public readonly string $tenantId,
        public readonly array $localeCodes,
        public readonly array $updatedKeys,
        public readonly array $versionHashes,
        public readonly array $etags,
    ) {}

    public function broadcastOn(): PrivateChannel
    {
        return new PrivateChannel("tenant.{$this->tenantId}.translations");
    }

    public function broadcastAs(): string
    {
        return 'translations.updated';
    }

    /**
     * @return array{localeCodes: list<string>, updatedKeys: list<string>, truncated: bool, newETag: string|null, versionHash: string|null, etags: array<string, string>, versionHashes: array<string, string>}
     */
    public function broadcastWith(): array
    {
        $first = $this->localeCodes[0] ?? null;

        return [
            'localeCodes' => $this->localeCodes,
            'updatedKeys' => array_slice($this->updatedKeys, 0, self::MAX_KEYS),
            'truncated' => count($this->updatedKeys) > self::MAX_KEYS,
            'newETag' => $first === null ? null : ($this->etags[$first] ?? null),
            'versionHash' => $first === null ? null : ($this->versionHashes[$first] ?? null),
            'etags' => $this->etags,
            'versionHashes' => $this->versionHashes,
        ];
    }
}
