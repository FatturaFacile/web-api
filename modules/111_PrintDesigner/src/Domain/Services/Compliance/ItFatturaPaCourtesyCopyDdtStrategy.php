<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Compliance;

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Support\ComplianceContext;
use Modules\PrintDesigner\Domain\Support\LayoutWalker;
use Modules\PrintDesigner\Domain\Support\Violation;

/**
 * Italian fiscal and transport rules. FatturaPA courtesy copy: the legal disclaimer in the protected footer of every page, the SDI recipient code
 * and PEC, the VAT nature code (N1-N7) and the split payment / virtual stamp duty notices. DDT (DPR 472/1996): the cause of the transport, the
 * appearance of the goods, the number of packages, gross and net weight, the start date and time, the carriage terms (porto) and the carrier, driver
 * and recipient signature boxes.
 */
final class ItFatturaPaCourtesyCopyDdtStrategy implements IPrintLayoutComplianceStrategy
{
    /** Legal text printed on the courtesy copy of an electronic invoice (it stays in Italian in every language). */
    public const string DISCLAIMER = "Copia di cortesia della fattura elettronica. L'originale fiscale è disponibile nel cassetto fiscale dell'Agenzia delle Entrate / SDI";

    public const string DISCLAIMER_BINDING = 'Legal.CourtesyDisclaimer';

    public const array COURTESY_FIELDS = ['Document.Customer.SdiCode', 'Document.Customer.Pec', 'Legal.SplitPaymentNotice', 'Legal.StampDutyNotice'];

    public const array NATURA_FIELDS = ['Line.Natura', 'Vat.Natura'];

    public const array DDT_FIELDS = [
        'Transport.Reason', 'Transport.GoodsAppearance', 'Transport.PackagesCount', 'Transport.GrossWeight', 'Transport.NetWeight',
        'Transport.StartDateTime', 'Transport.Port',
    ];

    public const array DDT_SIGNATURES = ['carrier', 'driver', 'recipient'];

    private const float TOLERANCE = 0.01;

    public function name(): string
    {
        return 'it_fattura_pa_courtesy_copy_ddt';
    }

    public function supports(ComplianceContext $context): bool
    {
        return $context->zone(ZoneType::ITALIAN_COURTESY_FOOTER) !== null || $context->documentType === DocumentType::DELIVERY_NOTE_DDT;
    }

    public function check(ComplianceContext $context): array
    {
        $violations = [];

        if ($context->zone(ZoneType::ITALIAN_COURTESY_FOOTER) !== null) {
            array_push($violations, ...$this->checkCourtesyCopy($context));
        }

        if ($context->documentType === DocumentType::DELIVERY_NOTE_DDT) {
            array_push($violations, ...$this->checkDdt($context));
        }

        return $violations;
    }

    /**
     * @return list<Violation>
     */
    private function checkCourtesyCopy(ComplianceContext $context): array
    {
        $zone = ZoneType::ITALIAN_COURTESY_FOOTER->value;
        $violations = [];
        $paths = LayoutWalker::boundPaths($context->layout);
        $limit = $context->page->height - ZoneType::COURTESY_FOOTER_HEIGHT_MM;
        $disclaimerSeen = false;

        foreach ($context->elements() as $element) {
            if (! $this->carriesDisclaimer($element)) {
                continue;
            }

            $disclaimerSeen = true;
            $id = (string) ($element['id'] ?? '');
            $y = (float) $element['abs_y'];

            if ($y < $limit - self::TOLERANCE) {
                $violations[] = Violation::error('courtesy_disclaimer_outside_zone', ['limit' => $limit], $id, $zone)
                    ->at((float) $element['abs_x'], $y, (float) ($element['width'] ?? 0), (float) ($element['height'] ?? 0), $limit);
            }

            if (($element['region'] ?? 'body') !== 'footer' && ($element['repeat'] ?? 'first') !== 'all') {
                $violations[] = Violation::error('courtesy_disclaimer_not_repeated', [], $id, $zone);
            }
        }

        if (! $disclaimerSeen) {
            $violations[] = Violation::error('courtesy_disclaimer_missing', [], null, $zone);
        }

        foreach (self::COURTESY_FIELDS as $field) {
            if (! in_array($field, $paths, true)) {
                $violations[] = Violation::error('courtesy_field_missing', ['field' => $field], null, $zone);
            }
        }

        if (array_intersect(self::NATURA_FIELDS, $paths) === []) {
            $violations[] = Violation::error('courtesy_natura_missing', ['fields' => implode(', ', self::NATURA_FIELDS)], null, $zone);
        }

        return $violations;
    }

    /**
     * @return list<Violation>
     */
    private function checkDdt(ComplianceContext $context): array
    {
        $violations = [];
        $paths = LayoutWalker::boundPaths($context->layout);

        foreach (self::DDT_FIELDS as $field) {
            if (! in_array($field, $paths, true)) {
                $violations[] = Violation::error('ddt_field_missing', ['field' => $field]);
            }
        }

        $roles = array_map(static fn (array $box): string => (string) ($box['role'] ?? ''), LayoutWalker::ofType($context->layout, 'signature_box'));

        foreach (self::DDT_SIGNATURES as $role) {
            if (! in_array($role, $roles, true)) {
                $violations[] = Violation::error('ddt_signature_missing', ['role' => $role]);
            }
        }

        return $violations;
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private function carriesDisclaimer(array $element): bool
    {
        $content = (string) ($element['content'] ?? '');

        if (str_contains($content, '{{'.self::DISCLAIMER_BINDING.'}}') || str_contains($content, '{{ '.self::DISCLAIMER_BINDING.' }}')) {
            return true;
        }

        if (isset($element['binding']) && is_string($element['binding']) && trim($element['binding'], '{} ') === self::DISCLAIMER_BINDING) {
            return true;
        }

        return str_contains($this->normalise(strip_tags($content)), $this->normalise(self::DISCLAIMER));
    }

    private function normalise(string $text): string
    {
        return mb_strtolower((string) preg_replace('/\s+/u', ' ', trim(str_replace(['’', '`'], "'", $text))));
    }
}
