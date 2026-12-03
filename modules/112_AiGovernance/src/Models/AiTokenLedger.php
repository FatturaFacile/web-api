<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Concerns\HasUuidV7;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Model;
use Modules\AiGovernance\Domain\Exceptions\ImmutableAuditLogException;

/**
 * Append only consumption ledger: one row per model call, with the price list applied. It holds token counts and costs, never prompts or personal data.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $user_id
 * @property string|null $department_id
 * @property string|null $audit_log_id
 * @property string $feature_code
 * @property string $provider
 * @property string $model_name
 * @property string $region_code
 * @property int $input_tokens
 * @property int $output_tokens
 * @property int $total_tokens
 * @property string $unit_input_cost
 * @property string $unit_output_cost
 * @property string $estimated_cost
 * @property string $currency
 * @property string $billing_period
 * @property CarbonInterface|null $created_at
 */
final class AiTokenLedger extends Model
{
    use BelongsToTenant;
    use HasUuidV7;

    public const UPDATED_AT = null;

    protected $table = 'ai_token_ledgers';

    protected $keyType = 'string';

    public $incrementing = false;

    protected $guarded = ['id'];

    protected static function booted(): void
    {
        static::updating(static function (): never {
            throw new ImmutableAuditLogException;
        });
        static::deleting(static function (): never {
            throw new ImmutableAuditLogException;
        });
    }

    protected function casts(): array
    {
        return [
            'input_tokens' => 'integer',
            'output_tokens' => 'integer',
            'total_tokens' => 'integer',
            'unit_input_cost' => 'decimal:6',
            'unit_output_cost' => 'decimal:6',
            'estimated_cost' => 'decimal:6',
            'created_at' => 'datetime',
        ];
    }
}
