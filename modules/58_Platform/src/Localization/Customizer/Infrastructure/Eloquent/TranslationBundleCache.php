<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Eloquent;

use Carbon\CarbonInterface;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * The compiled bundle of a tenant and locale with the delta manifest the offline clients (WPF, Flutter) sync from.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $locale_code
 * @property string $etag_hash
 * @property array<string, string> $compiled_flat_json_payload
 * @property array<string, mixed> $delta_manifest_json
 * @property CarbonInterface|null $last_invalidated_at
 */
final class TranslationBundleCache extends Model
{
    use BelongsToTenant, HasUuids;

    protected $table = 'translation_bundle_caches';

    protected $guarded = ['id'];

    protected function casts(): array
    {
        return ['compiled_flat_json_payload' => 'array', 'delta_manifest_json' => 'array', 'last_invalidated_at' => 'datetime'];
    }
}
