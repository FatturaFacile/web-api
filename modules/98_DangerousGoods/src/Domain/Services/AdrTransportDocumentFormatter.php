<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Services;

use Modules\DangerousGoods\Domain\ValueObjects\AdrLine;

/**
 * Official description of the dangerous goods in the transport document (ADR 5.4.1.1.1): UN number, proper shipping name (with the technical name of the
 * N.O.S. entries), class with the subsidiary labels, packing group and tunnel restriction code, plus the environmental hazard mention and the statements of the
 * 1,000 point exemption and of the limited quantities. The fixed phrases come from the translation store (group ADR), they are passed in by the caller.
 */
final class AdrTransportDocumentFormatter
{
    /**
     * UN 1263 PAINT, 3, II, (D/E) - the technical name in parentheses after the name, the subsidiary labels in parentheses after the class.
     *
     * @param  array<string, string>  $phrases  ADR.PRINT.* texts of the document language
     */
    public function description(AdrLine $line, string $language, array $phrases = []): string
    {
        $name = mb_strtoupper($line->properShippingNames[$language] ?? $line->properShippingNames['en'] ?? $line->label);
        $technical = $line->technicalNames[$language] ?? $line->technicalNames['en'] ?? null;
        $head = 'UN '.$line->unNumber.' '.$name.($technical !== null && $technical !== '' ? ' ('.$technical.')' : '');

        // ADR 5.4.1.1.1: the class is followed by the subsidiary hazard labels only; the label of the class itself is not repeated.
        $subsidiary = array_values(array_filter($line->labels, static fn (string $label): bool => $label !== $line->hazardClass));
        $class = $line->hazardClass.($subsidiary === [] ? '' : ' ('.implode(', ', $subsidiary).')');
        $parts = [$head, $class];

        if ($line->packingGroup !== null && $line->packingGroup !== '') {
            $parts[] = $line->packingGroup;
        }

        if ($line->tunnelCode !== null && $line->tunnelCode !== '') {
            $parts[] = '('.$line->tunnelCode.')';
        }

        $text = implode(', ', $parts);

        if ($line->environmentallyHazardous && isset($phrases['ENVIRONMENTALLY_HAZARDOUS'])) {
            $text .= ', '.$phrases['ENVIRONMENTALLY_HAZARDOUS'];
        }

        return $text;
    }

    /**
     * "Transport according to 1.1.3.6 ADR - Total points: 640/1000".
     *
     * @param  array<string, string>  $phrases
     */
    public function exemptionStatement(float $points, float $threshold, array $phrases): string
    {
        return strtr($phrases['EXEMPTION_1136'] ?? '', [
            '{points}' => $this->number($points),
            '{threshold}' => $this->number($threshold),
        ]);
    }

    /**
     * "Limited quantities: 120 kg gross".
     *
     * @param  array<string, string>  $phrases
     */
    public function limitedQuantityStatement(float $grossKg, array $phrases): string
    {
        return strtr($phrases['LIMITED_QUANTITIES'] ?? '', ['{kg}' => $this->number($grossKg)]);
    }

    private function number(float $value): string
    {
        return rtrim(rtrim(number_format($value, 3, '.', ''), '0'), '.');
    }
}
