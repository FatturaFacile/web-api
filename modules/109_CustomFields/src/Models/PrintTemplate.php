<?php

declare(strict_types=1);

namespace Modules\CustomFields\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Print / PDF template of a document type. System templates have no company (global, read only: a company duplicates them to customise); the blocks hold
 * label keys, never literal sentences, so the texts come from the seeded translations in the language of the document.
 *
 * @property string $document_type
 * @property string $code
 * @property string $name
 * @property string|null $description
 * @property string|null $language
 * @property string|null $brand
 * @property string|null $product_line
 * @property string $page_format
 * @property string $orientation
 * @property array<string, mixed>|null $margins
 * @property array<string, mixed>|null $fonts
 * @property array<string, mixed>|null $palette
 * @property list<array<string, mixed>> $blocks
 * @property string|null $custom_css
 * @property bool $is_default
 * @property bool $is_system
 * @property bool $is_active
 * @property int $version
 */
final class PrintTemplate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    public const array DOCUMENT_TYPES = ['invoice', 'quote', 'delivery_note'];

    protected $table = 'print_templates';

    protected function casts(): array
    {
        return [
            'margins' => 'array',
            'fonts' => 'array',
            'palette' => 'array',
            'blocks' => 'array',
            'is_default' => 'boolean',
            'is_system' => 'boolean',
            'is_active' => 'boolean',
            'version' => 'integer',
        ];
    }
}
