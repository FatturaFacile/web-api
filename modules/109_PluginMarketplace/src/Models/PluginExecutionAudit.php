<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Models;

use Carbon\CarbonInterface;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * One sandboxed hook or extension point execution: duration, outcome and error. It is itself the log, so it is a plain model (no ledger entry per row);
 * the tenant scope keeps a company on its own rows and the executor always writes the tenant explicitly.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $plugin_id
 * @property string $hook_event_name
 * @property string|null $extension_point
 * @property int $duration_ms
 * @property bool $success
 * @property string|null $error_log
 * @property CarbonInterface $executed_at
 */
final class PluginExecutionAudit extends Model
{
    use HasUuids;

    public $timestamps = false;

    protected $table = 'plugin_execution_audits';

    protected $guarded = [];

    protected static function booted(): void
    {
        self::addGlobalScope(new TenantScope);
    }

    protected function casts(): array
    {
        return [
            'duration_ms' => 'integer',
            'success' => 'boolean',
            'executed_at' => 'datetime',
        ];
    }
}
