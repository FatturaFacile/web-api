<?php

declare(strict_types=1);

namespace Modules\CustomFields\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Tabs, collapsible sections and ordering of the custom fields of an entity form. Shape of `layout`:
 * {"tabs": [{"key", "label_key"|"label", "sections": [{"key", "label", "collapsible", "collapsed", "columns", "fields": ["field_key", ...]}]}]}.
 *
 * @property string $entity_type
 * @property array<string, mixed> $layout
 */
final class CustomFormLayout extends BaseEnterpriseModel
{
    protected $table = 'custom_form_layouts';

    protected function casts(): array
    {
        return ['layout' => 'array'];
    }
}
