<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\PrintDesigner\Domain\Enums\FieldDataType;
use Modules\PrintDesigner\Domain\Support\BindingText;

/**
 * A data binding a template can use: a standard field (null tenant, read-only) or a custom calculated field of the tenant.
 *
 * @property string $document_type a document type or `*` for every type
 * @property string $field_path `{{Document.Customer.VatNumber}}`
 * @property string $category
 * @property string $translation_key key of the seeded dictionary
 * @property FieldDataType $data_type
 * @property string|null $calculation_formula
 * @property string|null $conditional_visibility_expression
 * @property array<string, mixed>|null $localized_format_rule
 * @property bool $is_system
 */
final class TemplateDataBindingField extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'template_data_binding_fields';

    protected function casts(): array
    {
        return [
            'data_type' => FieldDataType::class,
            'localized_format_rule' => 'array',
            'is_system' => 'boolean',
        ];
    }

    /** The data path without braces (`Document.Customer.VatNumber`). */
    public function path(): string
    {
        return BindingText::strip($this->field_path);
    }
}
