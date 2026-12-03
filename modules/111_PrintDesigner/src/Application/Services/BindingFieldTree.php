<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Services;

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Services\BindingCatalog;
use Modules\PrintDesigner\Models\TemplateDataBindingField;

/**
 * The data-binding fields a designer can drag onto the canvas, grouped by category: the standard fields (null tenant) and the custom calculated fields
 * of the tenant that apply to the document type.
 */
final class BindingFieldTree
{
    /**
     * @return list<array{key: string, translation_key: string, children: list<TemplateDataBindingField>}>
     */
    public function forDocumentType(?DocumentType $type): array
    {
        $query = TemplateDataBindingField::query()->orderBy('field_path');

        if ($type !== null) {
            $query->whereIn('document_type', ['*', $type->value]);
        }

        $groups = [];
        $seen = [];

        foreach ($query->get() as $field) {
            // A standard path that applies to several document types is stored once per type: the tree lists it once.
            if (isset($seen[$field->field_path])) {
                continue;
            }

            $seen[$field->field_path] = true;
            $groups[$field->category][] = $field;
        }

        $tree = [];

        foreach (BindingCatalog::CATEGORIES as $category) {
            if (isset($groups[$category])) {
                $tree[] = ['key' => $category, 'translation_key' => 'PRINTD.CAT.'.$category, 'children' => $groups[$category]];
            }
        }

        return $tree;
    }
}
