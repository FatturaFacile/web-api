#!/usr/bin/env python3
"""Line and branch coverage gate over the union of several coverlet JSON reports.

The first report fixes the scope (its source files, that is the Include list of the test project that wrote it); the
other reports only add the hits of those files. A branch is covered when any report ran it, so the two sides of a
condition may come from different test runs.

Usage: coverage-gate.py <threshold> <scope report> <more reports> [<more reports> ...]
Exit code: 0 when both totals reach the threshold, 1 when one is below it, 2 when a report is missing.
"""
import json
import os
import sys


def load(path):
    """Returns {source file: ({line: hit}, {branch: hit})}."""
    with open(path, encoding="utf-8-sig") as handle:
        report = json.load(handle)
    files = {}
    for module in report.values():
        for file, classes in module.items():
            lines, branches = files.setdefault(file, ({}, {}))
            for class_name, methods in classes.items():
                for method_name, method in methods.items():
                    for number, hits in method["Lines"].items():
                        lines[number] = lines.get(number, False) or hits > 0
                    for branch in method["Branches"]:
                        key = (class_name, method_name, branch["Line"], branch["Offset"], branch["Path"], branch["Ordinal"])
                        branches[key] = branches.get(key, False) or branch["Hits"] > 0
    return files


def main(arguments):
    if len(arguments) < 3 or not all(os.path.isfile(path) for path in arguments[1:]):
        print(f"::error::Coverage gate: a report is missing ({' '.join(arguments[1:]) or 'none given'})")
        return 2
    threshold = float(arguments[0])
    scope = load(arguments[1])
    for path in arguments[2:]:
        for file, found in load(path).items():
            if file not in scope:
                continue
            for target, source in zip(scope[file], found):
                for key, hit in source.items():
                    target[key] = target.get(key, False) or hit

    percentages = {}
    for name, position in (("line", 0), ("branch", 1)):
        covered = sum(sum(entry[position].values()) for entry in scope.values())
        total = sum(len(entry[position]) for entry in scope.values())
        percentages[name] = 100.0 * covered / total if total else 0.0
        print(f"{name} coverage: {percentages[name]:.2f}% ({covered}/{total})")

    passed = all(value >= threshold for value in percentages.values())
    summary = os.environ.get("GITHUB_STEP_SUMMARY")
    if summary:
        with open(summary, "a", encoding="utf-8") as handle:
            handle.write(f"\n### Application and Domain coverage (unit and integration tests)\n\n"
                         f"Line {percentages['line']:.2f}%, branch {percentages['branch']:.2f}% "
                         f"(threshold {threshold:g}%): {'passed' if passed else 'below the threshold'}\n")
    return 0 if passed else 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
