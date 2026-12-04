<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Models;

use Enterprise\Foundation\Concerns\HasUuidV7;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Modules\SandboxProvisioning\Domain\Enums\SinkholeChannel;

/**
 * What the sink-hole caught: an outbound e-mail, SMS, notification, SDI file, eBill transmission, banking call or webhook that would have left the
 * sandbox. tenant_id is the sandbox tenant; the queries filter on it explicitly because the logs are also read by the administrator of the production tenant.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $sandbox_environment_id
 * @property SinkholeChannel $channel
 * @property string|null $destination
 * @property string|null $subject
 * @property array<string, mixed>|null $payload
 * @property string|null $payload_hash
 * @property string $status
 * @property Carbon $occurred_at
 */
final class SandboxOutboundSinkholeLog extends Model
{
    use HasUuidV7;

    protected $table = 'sandbox_outbound_sinkhole_logs';

    protected $guarded = ['id', 'created_at', 'updated_at'];

    protected function casts(): array
    {
        return [
            'channel' => SinkholeChannel::class,
            'payload' => 'array',
            'occurred_at' => 'datetime',
        ];
    }
}
