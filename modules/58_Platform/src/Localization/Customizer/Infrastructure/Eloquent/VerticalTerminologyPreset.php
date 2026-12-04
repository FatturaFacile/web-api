<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Eloquent;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * A terminology package of a vertical (funeral, legal, real estate, construction): global reference data, read by every tenant.
 *
 * @property string $id
 * @property string $vertical_code
 * @property string $name_key
 * @property string|null $description_key
 * @property array<string, array<string, string>> $locale_dictionaries_json
 * @property bool $auto_apply_on_module_activation
 * @property string $version_hash
 */
final class VerticalTerminologyPreset extends Model
{
    use HasUuids;

    protected $table = 'vertical_terminology_presets';

    protected $guarded = ['id'];

    protected function casts(): array
    {
        return ['locale_dictionaries_json' => 'array', 'auto_apply_on_module_activation' => 'boolean'];
    }
}
