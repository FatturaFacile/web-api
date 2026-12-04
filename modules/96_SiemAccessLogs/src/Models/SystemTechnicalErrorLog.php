<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Models;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Modules\SiemAccessLogs\Domain\Enums\ErrorSeverity;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;

/**
 * A technical error correlated by its W3C trace id across the Angular, WPF, mobile, Laravel, .NET and queue components. Message, stack trace and
 * context are redacted before they reach this table.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $trace_id
 * @property string|null $span_id
 * @property ServiceComponent $service_component
 * @property ErrorSeverity $severity
 * @property string|null $exception_class
 * @property string $message
 * @property string|null $stack_trace_sanitized
 * @property string|null $request_route
 * @property int|null $http_status_code
 * @property array<string, mixed>|null $context_sanitized
 * @property CarbonInterface $occurred_at
 */
final class SystemTechnicalErrorLog extends Model
{
    use HasUuids;

    public $timestamps = false;

    protected $table = 'system_technical_error_logs';

    protected $guarded = [];

    protected $dateFormat = 'Y-m-d H:i:s.u';

    protected function casts(): array
    {
        return [
            'service_component' => ServiceComponent::class,
            'severity' => ErrorSeverity::class,
            'context_sanitized' => 'array',
            'http_status_code' => 'integer',
            'occurred_at' => 'datetime',
        ];
    }

    /**
     * @param  Builder<SystemTechnicalErrorLog>  $query
     * @return Builder<SystemTechnicalErrorLog>
     */
    public function scopeForTenant(Builder $query, string $tenantId): Builder
    {
        return $query->where('tenant_id', $tenantId);
    }
}
