<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Models;

use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * An offline sale the server could not accept; it waits for a manager to decide.
 */
final class RetailSyncConflict extends Model
{
    use BelongsToTenant, HasUuids;

    protected $table = 'retail_sync_conflicts';

    protected $fillable = ['tenant_id', 'client_uuid', 'pos_terminal_id', 'reason', 'message', 'payload', 'resolution', 'resolved_at', 'resolved_by'];

    protected function casts(): array
    {
        return ['payload' => 'array', 'resolved_at' => 'datetime'];
    }
}
