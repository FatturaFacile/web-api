<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Modules\UniversitySis\Domain\Enums\EctsGrade;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;

/**
 * Statistical conversion of the ECTS relative grade (A-F) of a host institution into the home scale: Italian 18-30 (A may carry the honours) or Swiss
 * 1.0-6.0. An agreement can carry its own table that replaces the default one.
 */
final class EctsGradeConverter
{
    /**
     * @param  array<string, mixed>  $defaults  The `university_sis.ects_conversion` configuration.
     */
    public function __construct(private readonly array $defaults, private readonly GradePolicy $grades = new GradePolicy) {}

    /**
     * @param  array<string, mixed>|null  $override  Table of the agreement, keyed by the ECTS letter.
     * @return array{grade: float, laude: bool, passed: bool}
     *
     * @throws UniversitySisException
     */
    public function convert(EctsGrade $ects, GradeScale $scale, ?array $override = null): array
    {
        $key = $scale === GradeScale::It30110 ? 'it' : 'ch';
        $table = $override !== null && $override !== [] ? $override : (array) ($this->defaults[$key] ?? []);

        if (! array_key_exists($ects->value, $table) || ! is_numeric($table[$ects->value])) {
            throw UniversitySisException::because('ects_grade_not_convertible', ['grade' => $ects->value]);
        }

        $grade = (float) $table[$ects->value];
        $laude = $scale === GradeScale::It30110 && $ects === EctsGrade::A && (bool) ($this->defaults['it_laude_for_a'] ?? false) && $grade >= $this->grades->maxMark($scale);

        return ['grade' => $grade, 'laude' => $laude, 'passed' => $this->grades->passes($scale, $grade)];
    }
}
