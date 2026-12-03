<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Models;

use Enterprise\Foundation\Concerns\HasUuidV7;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\InvocationStatus;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;

/**
 * One AI invocation, written once and never changed (append-only, so no audit chain and no soft delete): tokens, cost, latency,
 * cache hit, redaction count and outcome. It carries no prompt and no answer.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $user_id
 * @property TaskCapability $task_capability
 * @property AiProvider $provider_used
 * @property string $model_used
 * @property bool $is_fallback
 * @property bool $is_cache_hit
 * @property int $input_tokens
 * @property int $output_tokens
 * @property string $estimated_cost
 * @property string $currency
 * @property int $latency_ms
 * @property int $pii_redacted_count
 * @property InvocationStatus $status
 * @property string|null $error_code
 * @property Carbon|null $created_at
 */
final class AiInvocationTelemetry extends Model
{
    use BelongsToTenant, HasUuidV7;

    public const UPDATED_AT = null;

    protected $table = 'ai_invocation_telemetries';

    protected $guarded = ['id', 'created_at'];

    protected function casts(): array
    {
        return [
            'task_capability' => TaskCapability::class,
            'provider_used' => AiProvider::class,
            'status' => InvocationStatus::class,
            'is_fallback' => 'boolean',
            'is_cache_hit' => 'boolean',
            'input_tokens' => 'integer',
            'output_tokens' => 'integer',
            'estimated_cost' => 'decimal:6',
            'latency_ms' => 'integer',
            'pii_redacted_count' => 'integer',
        ];
    }
}
