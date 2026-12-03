<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Support;

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\ZoneType;

/**
 * What a compliance strategy inspects: the layout, its sheet, the document type and the protected zones of the template.
 */
final readonly class ComplianceContext
{
    /**
     * @param  array<string, mixed>  $layout
     * @param  list<ZoneSpec>  $zones
     */
    public function __construct(
        public DocumentType $documentType,
        public PageGeometry $page,
        public array $layout,
        public array $zones = [],
    ) {}

    public function zone(ZoneType $type): ?ZoneSpec
    {
        foreach ($this->zones as $zone) {
            if ($zone->type === $type) {
                return $zone;
            }
        }

        return null;
    }

    /**
     * Every element of the layout with its page position.
     *
     * @return list<array<string, mixed>>
     */
    public function elements(): array
    {
        return LayoutWalker::flatten($this->layout);
    }
}
