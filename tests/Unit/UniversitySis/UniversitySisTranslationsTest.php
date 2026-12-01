<?php

declare(strict_types=1);

use Database\Seeders\Translations\UniversitySisCatalogTranslations;
use Database\Seeders\Translations\UniversitySisUiFrontendTranslations;
use Modules\UniversitySis\Domain\Enums\BookingStatus;
use Modules\UniversitySis\Domain\Enums\CareerEventType;
use Modules\UniversitySis\Domain\Enums\CourseCategory;
use Modules\UniversitySis\Domain\Enums\DegreeLevel;
use Modules\UniversitySis\Domain\Enums\EctsGrade;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\ExamSessionStatus;
use Modules\UniversitySis\Domain\Enums\ExportKind;
use Modules\UniversitySis\Domain\Enums\FeeComponent;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Enums\Jurisdiction;
use Modules\UniversitySis\Domain\Enums\MobilityProgramme;
use Modules\UniversitySis\Domain\Enums\MobilityStatus;
use Modules\UniversitySis\Domain\Enums\PaymentStatus;
use Modules\UniversitySis\Domain\Enums\PrerequisiteRule;
use Modules\UniversitySis\Domain\Enums\StudentDecision;
use Modules\UniversitySis\Domain\Enums\StudyPlanStatus;
use Modules\UniversitySis\Domain\Enums\ThesisStatus;
use Modules\UniversitySis\Domain\Enums\TranscriptOrigin;
use Modules\UniversitySis\Domain\Enums\TuitionRegime;

const UNI_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @return array<int|string, mixed>
 */
function uniFlatten(array $values, string $prefix = ''): array
{
    $flat = [];

    foreach ($values as $key => $value) {
        is_array($value) ? $flat += uniFlatten($value, $prefix.$key.'.') : $flat[$prefix.$key] = $value;
    }

    return $flat;
}

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        DegreeLevel::class, Jurisdiction::class, GradeScale::class, CourseCategory::class, PrerequisiteRule::class, EnrollmentStatus::class, CareerEventType::class, StudyPlanStatus::class,
        TuitionRegime::class, FeeComponent::class, PaymentStatus::class, ExamSessionStatus::class, BookingStatus::class, StudentDecision::class, TranscriptOrigin::class,
        MobilityProgramme::class, MobilityStatus::class, ThesisStatus::class, EctsGrade::class, ExportKind::class,
    ];

    foreach (UNI_LOCALES as $locale) {
        $texts = UniversitySisCatalogTranslations::all($locale);

        foreach ($enums as $enum) {
            foreach ($enum::cases() as $case) {
                expect($texts)->toHaveKey($case->labelKey());
                expect(trim($texts[$case->labelKey()]))->not->toBe('');
            }
        }
    }
});

test('the diagnostics, eligibility reasons and fee notes are translated in the four languages', function (): void {
    $keys = [
        'UNI.DIAG.unknown_course', 'UNI.DIAG.total_credits_below_required', 'UNI.DIAG.total_credits_exceeds_limit', 'UNI.DIAG.category_below_minimum', 'UNI.DIAG.category_above_maximum',
        'UNI.DIAG.mandatory_course_missing', 'UNI.DIAG.prerequisite_not_in_plan', 'UNI.DIAG.prerequisite_scheduled_later',
        'UNI.ELIGIBILITY.study_plan.course_not_in_approved_plan', 'UNI.ELIGIBILITY.prerequisites.prerequisites_not_passed', 'UNI.ELIGIBILITY.tuition_regularity.overdue_installments',
        'UNI.ELIGIBILITY.anvur_survey.survey_not_completed', 'UNI.FEE_NOTE.no_tax_area', 'UNI.FEE_NOTE.merit_reduction', 'UNI.FEE_NOTE.ciu_contribution_billed_to_canton', 'UNI.GRADE.PASS',
    ];

    foreach (UNI_LOCALES as $locale) {
        $texts = UniversitySisCatalogTranslations::all($locale);

        foreach ($keys as $key) {
            expect($texts)->toHaveKey($key);
            expect(trim($texts[$key]))->not->toBe('');
        }
    }
});

test('the API messages and errors reach the client dictionary in every language', function (): void {
    foreach (UNI_LOCALES as $locale) {
        $lang = require lang_path($locale.'/university_sis.php');
        $texts = UniversitySisCatalogTranslations::all($locale);

        foreach (array_keys($lang['errors']) as $code) {
            expect($texts)->toHaveKey('UNI.ERR.'.$code);
        }

        foreach (array_keys($lang['messages']) as $code) {
            expect($texts)->toHaveKey('UNI.MSG.'.$code);
        }
    }
});

test('the four language files have the same keys', function (): void {
    $reference = array_keys(uniFlatten(require lang_path('en/university_sis.php')));

    foreach (['it', 'de', 'fr'] as $locale) {
        $keys = array_keys(uniFlatten(require lang_path($locale.'/university_sis.php')));

        expect(array_values(array_diff($reference, $keys)))->toBe([])
            ->and(array_values(array_diff($keys, $reference)))->toBe([]);
    }
});

test('every error code the module raises has a translated message', function (): void {
    $codes = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/97_UniversitySis/src', FilesystemIterator::SKIP_DOTS)) as $file) {
        if ($file->getExtension() === 'php' && preg_match_all("/UniversitySisException::because\\('([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $matches) > 0) {
            $codes = array_merge($codes, $matches[1]);
        }
    }

    $errors = (require lang_path('en/university_sis.php'))['errors'];

    expect(array_values(array_diff(array_unique($codes), array_keys($errors))))->toBe([]);
});

test('the user interface dictionary has every key in the four languages', function (): void {
    $reference = UniversitySisUiFrontendTranslations::all('en');

    expect($reference)->not->toBe([]);

    foreach (UNI_LOCALES as $locale) {
        $texts = UniversitySisUiFrontendTranslations::all($locale);

        expect(array_keys($texts))->toBe(array_keys($reference));

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('');
        }
    }
});
