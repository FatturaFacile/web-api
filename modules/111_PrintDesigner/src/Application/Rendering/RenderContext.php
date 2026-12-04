<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Modules\PrintDesigner\Application\Support\RenderDocument;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Services\Expression\ExpressionEvaluator;
use Modules\PrintDesigner\Domain\Services\Render\LocaleFormatter;
use Modules\PrintDesigner\Domain\Support\ZoneSpec;

/**
 * Everything the element renderers need besides the element: the document, the recipient formats and captions, the expression evaluator, the zones and the
 * format rule of each data path.
 */
final readonly class RenderContext
{
    /**
     * @param  list<ZoneSpec>  $zones
     * @param  array<string, array<string, mixed>>  $fieldFormats  data path => format (`['type' => 'currency']`)
     */
    public function __construct(
        public RenderDocument $document,
        public LocaleFormatter $formatter,
        public RenderLabels $labels,
        public ExpressionEvaluator $evaluator,
        public QrBillSlipHtml $slip,
        public array $zones,
        public array $fieldFormats,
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
}
