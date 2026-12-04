<?php

declare(strict_types=1);

namespace Modules\SDI\Gateways;

use App\Contracts\Sandbox\SandboxGuard;
use App\Models\Tenant;
use Illuminate\Http\Request;
use Illuminate\Support\Str;
use Modules\SDI\Contracts\SdiGateway;
use Modules\SDI\DTOs\SdiInboundItem;

/**
 * The SDI channel of a sandbox or demo tenant (Mod 105 sink-hole): the FatturaPA file is never handed to SDI, it is kept in the sink-hole log, where the
 * evaluator can inspect it, and the call answers as an accepted transmission.
 */
final class SandboxGateway implements SdiGateway
{
    public function __construct(private readonly SandboxGuard $guard) {}

    public function name(): string
    {
        return 'sandbox';
    }

    public function send(Tenant $tenant, string $fileName, string $xml): array
    {
        $uuid = (string) Str::uuid();

        $this->guard->capture('sdi', 'sdi:'.($tenant->vat_number ?? $tenant->getKey()), $fileName, [
            'file_name' => $fileName,
            'bytes' => strlen($xml),
            'sdi_uuid' => $uuid,
            'xml' => mb_substr($xml, 0, 20000),
        ], $tenant);

        return ['uuid' => $uuid, 'response' => ['file_name' => $fileName, 'bytes' => strlen($xml), 'accepted' => true, 'sandbox' => true]];
    }

    public function poll(Tenant $tenant): array
    {
        return [];
    }

    public function acknowledge(Tenant $tenant, SdiInboundItem $item): void {}

    public function verifyWebhook(Tenant $tenant, Request $request): bool
    {
        return false;
    }
}
