<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Services;

use Illuminate\Support\Collection;
use Modules\UniversitySis\Models\DegreeProgram;
use Modules\UniversitySis\Models\MobilityAgreement;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\ThesisGraduation;
use Modules\UniversitySis\Models\TranscriptRecord;

/**
 * Composes the bilingual Diploma Supplement (model of the European Commission, the Council of Europe and UNESCO): the eight sections with every label in the
 * primary language (Italian, German or French) and in English. All texts come from lang/{locale}/university_sis.php (`diploma` group), the values come
 * from the career, the booklet, the thesis and the mobility agreements.
 */
final class DiplomaSupplementComposer
{
    /**
     * @param  Collection<int, TranscriptRecord>  $records
     * @param  Collection<int, MobilityAgreement>  $mobility
     * @return list<array{section: int, title: array<string, string>, fields: list<array{key: string, label: array<string, string>, value: mixed}>}>
     */
    public function compose(StudentCareer $career, DegreeProgram $program, ThesisGraduation $thesis, Collection $records, Collection $mobility, string $institution, string $primary, string $secondary = 'en'): array
    {
        $locales = [$primary, $secondary];
        $text = fn (string $key): array => $this->both('university_sis.diploma.'.$key, $locales);
        $sectionTitle = fn (int $number): array => $this->both('university_sis.diploma.section_'.$number, $locales);
        $field = static fn (string $key, array $label, mixed $value): array => ['key' => $key, 'label' => $label, 'value' => $value];
        $scale = $program->degree_scale;
        $courses = $records->map(static fn (TranscriptRecord $r): array => [
            'code' => $r->course?->code,
            'name' => $r->course?->name,
            'credits' => $r->credits_cfu_ects,
            'grade' => $r->grade_display,
            'date' => $r->recorded_date->toDateString(),
            'origin' => $r->origin->value,
        ])->values()->all();

        return [
            ['section' => 1, 'title' => $sectionTitle(1), 'fields' => [
                $field('family_name', $text('family_name'), $career->last_name),
                $field('given_name', $text('given_name'), $career->first_name),
                $field('birth_date', $text('birth_date'), $career->birth_date?->toDateString()),
                $field('student_id', $text('student_id'), $career->matricola_number),
                $field('federal_student_id', $text('federal_student_id'), $career->sius_federal_id_ch),
            ]],
            ['section' => 2, 'title' => $sectionTitle(2), 'fields' => [
                $field('qualification_name', $text('qualification_name'), $program->name),
                $field('field_of_study', $text('field_of_study'), $program->ministerial_class ?? $program->sius_federal_code),
                $field('awarding_institution', $text('awarding_institution'), $institution),
                $field('instruction_language', $text('instruction_language'), $this->both('university_sis.diploma.language.'.$primary, $locales)),
            ]],
            ['section' => 3, 'title' => $sectionTitle(3), 'fields' => [
                $field('level_name', $text('level_name'), $this->both('university_sis.diploma.level.'.$program->level->value, $locales)),
                $field('official_length', $text('official_length'), ['years' => $program->standard_duration_years, 'credits' => $program->required_credits_cfu_ects, 'credit_system' => $program->jurisdiction->value === 'IT' ? 'CFU' : 'ECTS']),
                $field('access_requirements', $text('access_requirements'), $this->both('university_sis.diploma.access.'.$program->jurisdiction->value, $locales)),
            ]],
            ['section' => 4, 'title' => $sectionTitle(4), 'fields' => [
                $field('study_mode', $text('study_mode'), $this->both('university_sis.diploma.study_mode_value', $locales)),
                $field('program_requirements', $text('program_requirements'), $program->credit_rules ?? []),
                $field('courses', $text('courses'), $courses),
                $field('grading_scheme', $text('grading_scheme'), $this->both('university_sis.diploma.scale.'.$scale->value, $locales)),
                $field('overall_classification', $text('overall_classification'), $thesis->final_grade_display),
            ]],
            ['section' => 5, 'title' => $sectionTitle(5), 'fields' => [
                $field('further_study', $text('further_study'), $this->both('university_sis.diploma.further_study_value.'.$program->level->value, $locales)),
                $field('professional_status', $text('professional_status'), $this->both('university_sis.diploma.professional_status_value', $locales)),
            ]],
            ['section' => 6, 'title' => $sectionTitle(6), 'fields' => [
                $field('thesis_title', $text('thesis_title'), $thesis->thesis_title),
                $field('supervisor', $text('supervisor'), $thesis->co_supervisor_name),
                $field('mobility', $text('mobility'), $mobility->map(static fn (MobilityAgreement $m): array => ['programme' => $m->programme->value, 'host' => $m->host_institution_name, 'country' => $m->host_country, 'academic_year' => $m->academic_year])->values()->all()),
            ]],
            ['section' => 7, 'title' => $sectionTitle(7), 'fields' => [
                $field('certification_date', $text('certification_date'), $thesis->graduation_session_date?->toDateString()),
                $field('stamp_duty', $text('stamp_duty'), $thesis->virtual_stamp_duty_auth),
                $field('official_stamp', $text('official_stamp'), $institution),
            ]],
            ['section' => 8, 'title' => $sectionTitle(8), 'fields' => [
                $field('national_system', $text('national_system'), $this->both('university_sis.diploma.system.'.$program->jurisdiction->value, $locales)),
            ]],
        ];
    }

    /**
     * Printable HTML of a stored supplement: the primary language and the English text side by side.
     *
     * @param  list<array{section: int, title: array<string, string>, fields: list<array{key: string, label: array<string, string>, value: mixed}>}>  $sections
     */
    public function toHtml(array $sections, string $primary, string $secondary, string $title): string
    {
        $e = static fn (mixed $v): string => htmlspecialchars((string) $v, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
        $html = '<!DOCTYPE html><html lang="'.$e($primary).'"><head><meta charset="utf-8"><title>'.$e($title).'</title><style>body{font-family:sans-serif;margin:2rem}table{border-collapse:collapse;width:100%;margin-bottom:1.5rem}td,th{border:1px solid #999;padding:.4rem;vertical-align:top;text-align:left}h2{margin-top:1.5rem}</style></head><body><h1>'.$e($title).'</h1>';

        foreach ($sections as $section) {
            $html .= '<h2>'.$e($section['section']).'. '.$e($section['title'][$primary] ?? '').' / '.$e($section['title'][$secondary] ?? '').'</h2><table>';

            foreach ($section['fields'] as $field) {
                $html .= '<tr><th>'.$e($field['label'][$primary] ?? '').'<br><small>'.$e($field['label'][$secondary] ?? '').'</small></th><td>'.$this->renderValue($field['value'], $primary, $secondary, $e).'</td></tr>';
            }

            $html .= '</table>';
        }

        return $html.'</body></html>';
    }

    /**
     * @param  list<string>  $locales
     * @return array<string, string>
     */
    private function both(string $key, array $locales): array
    {
        $result = [];

        foreach ($locales as $locale) {
            $result[$locale] = (string) __($key, [], $locale);
        }

        return $result;
    }

    private function renderValue(mixed $value, string $primary, string $secondary, \Closure $e): string
    {
        if ($value === null || $value === []) {
            return '&mdash;';
        }

        if (! is_array($value)) {
            return $e($value);
        }

        if (isset($value[$primary]) && is_string($value[$primary])) {
            return $e($value[$primary]).'<br><small>'.$e($value[$secondary] ?? '').'</small>';
        }

        $rows = array_map(fn (mixed $item): string => is_array($item) ? $e(implode(' | ', array_map(static fn (mixed $v): string => is_array($v) ? json_encode($v, JSON_UNESCAPED_UNICODE) ?: '' : (string) $v, $item))) : $e($item), array_is_list($value) ? $value : [$value]);

        return implode('<br>', $rows);
    }
}
