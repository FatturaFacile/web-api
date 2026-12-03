<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Commands;

/**
 * Closes the digital minutes of an exam session with the qualified electronic signature (FEQ) of the commission president, records the accepted grades in
 * the electronic booklets and recomputes the grade point averages and the projected graduation score of every student.
 */
final readonly class CloseExamMinutesWithTeacherSignatureAndRecomputeGpaCommand
{
    public function __construct(
        public string $examSessionId,
        public string $signerUserId,
        public string $signerName,
        public string $certificateSerial,
        public string $certificateIssuer,
        public bool $actingAsRegistrar = false,
    ) {}
}
