<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Carbon\CarbonInterface;

/**
 * W3C Verifiable Credential in the Open Badges 3.0 shape for a degree. The credential carries a SHA-256 integrity hash of its canonical JSON (without the
 * hash itself); the institution key signature is attached by the credential wallet that publishes it.
 */
final class OpenBadgeBuilder
{
    public function __construct(private readonly FeqSealer $canonicalizer = new FeqSealer) {}

    /**
     * @param  list<string>  $contexts
     * @param  array{name: string, url: string}  $issuer
     * @param  array{id: string, family_name: string, given_name: string, matricola: string|null}  $subject
     * @param  array{name: string, level: string, credits: int, grade: string, language: string}  $degree
     * @return array{credential: array<string, mixed>, hash: string}
     */
    public function build(string $credentialId, array $contexts, array $issuer, array $subject, array $degree, CarbonInterface $issuedAt): array
    {
        $credential = [
            '@context' => $contexts,
            'id' => 'urn:uuid:'.$credentialId,
            'type' => ['VerifiableCredential', 'OpenBadgeCredential'],
            'name' => $degree['name'],
            'issuer' => ['id' => $issuer['url'], 'type' => ['Profile'], 'name' => $issuer['name']],
            'validFrom' => $issuedAt->toIso8601String(),
            'credentialSubject' => [
                'id' => 'urn:uuid:'.$subject['id'],
                'type' => ['AchievementSubject'],
                'identifier' => [['type' => 'IdentityObject', 'identityType' => 'studentId', 'hashed' => false, 'identityHash' => $subject['matricola'] ?? $subject['id']]],
                'achievement' => [
                    'id' => 'urn:uuid:'.$credentialId.':achievement',
                    'type' => ['Achievement'],
                    'achievementType' => 'Degree',
                    'name' => $degree['name'],
                    'inLanguage' => $degree['language'],
                    'creditsAvailable' => $degree['credits'],
                    'resultDescription' => [['type' => ['ResultDescription'], 'name' => 'Final grade', 'resultType' => 'GradePointAverage']],
                    'criteria' => ['narrative' => $degree['level']],
                ],
                'result' => [['type' => ['Result'], 'value' => $degree['grade']]],
            ],
        ];

        return ['credential' => $credential, 'hash' => hash('sha256', $this->canonicalizer->canonical($credential))];
    }
}
