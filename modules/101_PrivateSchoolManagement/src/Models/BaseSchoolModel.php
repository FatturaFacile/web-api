<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * Base Eloquent model for the PrivateSchoolManagement bounded context.
 *
 * @property string $id
 * @property string $tenant_id
 */
abstract class BaseSchoolModel extends Model
{
    use HasUuids;

    public $incrementing = false;

    protected $keyType = 'string';

    protected static function booted(): void
    {
        static::creating(function (self $model): void {
            if (empty($model->tenant_id)) {
                $user = auth()->user();
                $tenantId = $user !== null ? $user->tenant_id : (app()->bound('tenant_id') ? app('tenant_id') : null);
                if (is_string($tenantId) && $tenantId !== '') {
                    $model->tenant_id = $tenantId;
                }
            }
        });
    }

    /**
     * @param  Builder<static>  $query
     * @return Builder<static>
     */
    public function scopeForTenant(Builder $query, string $tenantId): Builder
    {
        return $query->where('tenant_id', $tenantId);
    }
}
