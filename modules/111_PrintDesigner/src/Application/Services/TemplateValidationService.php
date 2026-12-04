<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Services;

use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Domain\Services\BindingCatalog;
use Modules\PrintDesigner\Domain\Services\Compliance\LayoutComplianceChecker;
use Modules\PrintDesigner\Domain\Services\LayoutSchemaValidator;
use Modules\PrintDesigner\Domain\Support\ComplianceContext;
use Modules\PrintDesigner\Domain\Support\Violation;
use Modules\PrintDesigner\Models\TemplateDataBindingField;

/**
 * Validates a template before it is stored or previewed: sheet and zones, the layout structure with the binding and expression whitelist, and the
 * regulatory strategies (Swiss QR-bill style guide, Italian courtesy copy and DDT).
 */
final class TemplateValidationService
{
    public function __construct(private readonly LayoutSchemaValidator $layouts, private readonly LayoutComplianceChecker $compliance) {}

    /**
     * @return array{valid: bool, violations: list<Violation>, warnings: list<Violation>, compliance: array{six_certified: bool, fattura_pa_compliant: bool}}
     */
    public function inspect(TemplateDraft $draft): array
    {
        $violations = $this->violations($draft);
        $context = $this->context($draft);
        $errors = array_values(array_filter($violations, static fn (Violation $violation): bool => $violation->isError()));
        $warnings = array_values(array_filter($violations, static fn (Violation $violation): bool => ! $violation->isError()));

        return [
            'valid' => $errors === [],
            'violations' => $errors,
            'warnings' => $warnings,
            'compliance' => $this->compliance->badges($context, $violations),
        ];
    }

    /**
     * @throws PrintDesignerException with the violations when the template breaks a rule
     */
    public function assertCompliant(TemplateDraft $draft): void
    {
        $errors = array_values(array_filter($this->violations($draft), static fn (Violation $violation): bool => $violation->isError()));

        if ($errors !== []) {
            throw PrintDesignerException::notCompliant($errors);
        }
    }

    /**
     * The data paths a template of the type may use: the standard fields plus the custom calculated fields of the tenant.
     *
     * @return list<string>
     */
    public function allowedPaths(DocumentType $type): array
    {
        $custom = TemplateDataBindingField::query()
            ->where('is_system', false)
            ->whereIn('document_type', ['*', $type->value])
            ->get()
            ->map(static fn (TemplateDataBindingField $field): string => $field->path())
            ->all();

        return array_values(array_unique([...BindingCatalog::paths(), ...$custom]));
    }

    /**
     * @return list<Violation>
     */
    private function violations(TemplateDraft $draft): array
    {
        $violations = $this->sheetViolations($draft);
        $geometry = $draft->geometry();
        array_push($violations, ...$this->layouts->validate($draft->layout, $geometry, $this->allowedPaths($draft->documentType), $draft->css));

        // Compliance reads positions: skip it when the structure is already broken.
        $structural = array_filter($violations, static fn (Violation $violation): bool => $violation->isError() && in_array($violation->code, ['layout_elements_missing', 'element_geometry_invalid', 'element_type_invalid'], true));

        if ($structural === []) {
            array_push($violations, ...$this->compliance->check($this->context($draft)));
        }

        return $violations;
    }

    /**
     * @return list<Violation>
     */
    private function sheetViolations(TemplateDraft $draft): array
    {
        $violations = [];

        if ($draft->pageSize === PageSize::CUSTOM_LABEL && ($draft->customWidthMm === null || $draft->customHeightMm === null || $draft->customWidthMm < 20 || $draft->customHeightMm < 20 || $draft->customWidthMm > 500 || $draft->customHeightMm > 1000)) {
            $violations[] = Violation::error('custom_dimensions_required');
        }

        foreach ($draft->zones as $zone) {
            $applies = match ($zone->type) {
                ZoneType::SWISS_QR_BILL => in_array($draft->documentType, [DocumentType::INVOICE, DocumentType::QUOTE, DocumentType::DUNNING_LETTER], true),
                ZoneType::ITALIAN_COURTESY_FOOTER => $draft->documentType === DocumentType::INVOICE,
            };

            if (! $applies) {
                $violations[] = Violation::error('zone_not_applicable', ['zone' => $zone->type->value, 'document_type' => $draft->documentType->value], null, $zone->type->value);
            }
        }

        return $violations;
    }

    private function context(TemplateDraft $draft): ComplianceContext
    {
        return new ComplianceContext($draft->documentType, $draft->geometry(), $draft->layout, $draft->zones);
    }
}
