<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Eloquent;

use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * The text a tenant chose for one key in one locale.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $locale_code
 * @property string $resource_key
 * @property string|null $default_system_value
 * @property string $custom_tenant_value
 * @property string $module_scope
 * @property string $source manual, preset or import
 * @property string|null $updated_by_user_id
 * @property string $version_hash
 */
final class TenantTranslationOverride extends Model
{
    use BelongsToTenant, HasUuids;

    protected $table = 'tenant_translation_overrides';

    protected $guarded = ['id'];
}
