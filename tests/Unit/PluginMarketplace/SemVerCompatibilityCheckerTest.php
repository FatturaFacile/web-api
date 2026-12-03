<?php

declare(strict_types=1);

use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Services\SemVerCompatibilityChecker;
use Modules\PluginMarketplace\Domain\ValueObjects\SemVer;

test('semantic versions follow the precedence of SemVer 2.0.0', function (): void {
    $ordered = ['1.0.0-alpha', '1.0.0-alpha.1', '1.0.0-alpha.beta', '1.0.0-beta', '1.0.0-beta.2', '1.0.0-beta.11', '1.0.0-rc.1', '1.0.0', '1.0.1', '1.1.0', '2.0.0'];

    for ($i = 0; $i < count($ordered) - 1; $i++) {
        expect(SemVer::parse($ordered[$i])->compare(SemVer::parse($ordered[$i + 1])))->toBe(-1, $ordered[$i].' < '.$ordered[$i + 1])
            ->and(SemVer::parse($ordered[$i + 1])->compare(SemVer::parse($ordered[$i])))->toBe(1);
    }

    expect(SemVer::parse('1.2.3+build.5')->compare(SemVer::parse('1.2.3+build.9')))->toBe(0);
});

test('only well formed versions are accepted', function (): void {
    foreach (['1.0.0', '0.1.0', '10.20.30', '1.0.0-rc.1', '1.0.0+meta'] as $valid) {
        expect(SemVer::isValid($valid))->toBeTrue($valid);
    }

    foreach (['1.0', 'v1.0.0', '01.0.0', '1.0.0-', '1.0.0.0', 'latest', ''] as $invalid) {
        expect(SemVer::isValid($invalid))->toBeFalse($invalid);
    }

    expect(fn () => SemVer::parse('1.0'))->toThrow(InvalidArgumentException::class);
});

test('a plugin is compatible when the core is inside its declared range', function (): void {
    $checker = new SemVerCompatibilityChecker('1.4.0');

    expect($checker->isCompatible('1.0.0', null))->toBeTrue()
        ->and($checker->isCompatible('1.4.0', '1.4.0'))->toBeTrue()
        ->and($checker->isCompatible('1.5.0', null))->toBeFalse()
        ->and($checker->isCompatible('1.0.0', '1.3.9'))->toBeFalse()
        ->and($checker->isCompatible('1.0.0', '2.0.0'))->toBeTrue();
});

test('a core outside the range is refused with the stable error code', function (): void {
    $checker = new SemVerCompatibilityChecker('1.4.0');

    try {
        $checker->assertCompatible('2.0.0', null);
        $this->fail('The incompatible range was accepted.');
    } catch (PluginDomainException $error) {
        expect($error->errorCode())->toBe('core_version_incompatible')
            ->and($error->context())->toMatchArray(['core_version' => '1.4.0', 'min_core_version' => '2.0.0', 'max_core_version' => '*']);
    }
});

test('an upgrade goes forward only and a new major version needs the acceptance', function (): void {
    $checker = new SemVerCompatibilityChecker('1.0.0');

    $checker->assertUpgradePath('1.0.0', '1.0.1', false);
    $checker->assertUpgradePath('1.9.0', '2.0.0', true);

    foreach ([['1.0.0', '1.0.0'], ['1.2.0', '1.1.9'], ['1.0.0-rc.1', '1.0.0-beta.1']] as [$from, $to]) {
        expect(fn () => $checker->assertUpgradePath($from, $to, true))->toThrow(PluginDomainException::class, 'upgrade_not_newer');
    }

    expect(fn () => $checker->assertUpgradePath('1.9.0', '2.0.0', false))->toThrow(PluginDomainException::class, 'upgrade_breaking_not_accepted')
        ->and($checker->isMajorChange('1.9.0', '2.0.0'))->toBeTrue()
        ->and($checker->isMajorChange('1.0.0', '1.9.0'))->toBeFalse();
});
